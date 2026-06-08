import { Injectable } from '@angular/core';
import { MatchEventDebuggerWrapper } from '../models/match-event-debugger-wrapper';
import { MatchEvent } from '../models/models';
import { log } from 'mermaid/dist/logger';

@Injectable({
  providedIn: 'root',
})
export class EventDebuggerService {
  constructor() { }

  clearEvents() {
    localStorage.removeItem('matchEvents');
  }

  deleteEvent(id: number) {
    let events = this.getMatchEvents().filter((event) => event.id !== id);
    localStorage.setItem('matchEvents', JSON.stringify(events));
  }

  addMatchEvent(event: MatchEvent) {
    let events = this.getMatchEvents();
    const wrapper: MatchEventDebuggerWrapper = {
      id: events.length,
      creationDate: new Date(),
      matchEvent: event,
    };
    this.addMatchEventDebuggerWrapper(wrapper);
  }

  addMatchEventDebuggerWrapper(wrapper: MatchEventDebuggerWrapper) {
    let events = this.getMatchEvents();
    wrapper.id = events.length;
    wrapper.creationDate = new Date(wrapper.creationDate);
    events.unshift(wrapper);
    events = events.sort(
      (a, b) => b.creationDate.getTime() - a.creationDate.getTime(),
    );
    localStorage.setItem('matchEvents', JSON.stringify(events));
  }

  getMatchEvents(): MatchEventDebuggerWrapper[] {
    const serializedEvents = localStorage.getItem('matchEvents');
    if (serializedEvents) {
      return (JSON.parse(serializedEvents) as MatchEventDebuggerWrapper[]).map(
        (event) => {
          event.creationDate = new Date(event.creationDate);
          return event;
        },
      );
    } else {
      return [];
    }
  }

  public eventToMermaidGraph(event: MatchEventDebuggerWrapper): string {
    let graph =
      '---\nconfig:\n  class:\n    hideEmptyMembersBox: true\n---\nclassDiagram\n';
    graph = this.buildMermaidGraph(event.matchEvent, graph);
    return graph;
  }

  // Retourne un résumé lisible (texte) d'un MatchEvent (récursif)
  public eventToText(wrapperOrEvent: any): string {
    const event = wrapperOrEvent.matchEvent ? wrapperOrEvent.matchEvent : wrapperOrEvent;

    function summarize(e: any, depth = 0): string {
      const indent = '  '.repeat(depth);
      let line = '';
      switch ((e.eventType || '').toString()) {
        case 'PlayCard':
          line = `${indent}Player ${e.playerId} plays card ${e.playableCardId} (cost:${e.manaCost ?? '-'})`;
          break;
        case 'CardDamage':
          line = `${indent}Card ${e.playableCardId} takes ${e.damage ?? e.value} damage`;
          break;
        case 'CardDeath':
          line = `${indent}Card ${e.playableCardId} dies`;
          break;
        case 'PlayerDamage':
          line = `${indent}Player ${e.playerId} takes ${e.damage ?? e.value} damage`;
          break;
        case 'ApplyStatus':
          line = `${indent}Apply status ${e.status?.name ?? e.statusId} to card ${e.playableCardId} value ${e.value}`;
          break;
        case 'Poison':
        case 'PoisonTick':
          line = `${indent}Poison on ${e.playableCardId ?? e.playerId} - ${e.damage ?? e.value ?? '-'} dmg`;
          break;
        case 'Stunned':
        case 'StunnedDecrement':
          line = `${indent}Stunned on ${e.playableCardId} -> ${e.value ?? '-'} turns`;
          break;
        case 'Chaos':
          line = `${indent}Chaos on ${e.playableCardId} (attack:${e.attack ?? '-'} def:${e.defense ?? '-'})`;
          break;
        case 'Earthquake':
          if (Array.isArray(e.affectedCards)) {
            const list = e.affectedCards.map((a: any) => `${a.playableCardId} (${a.damage ?? a.value ?? 0})`).join(', ');
            line = `${indent}Earthquake -> ${list}`;
          } else {
            line = `${indent}Earthquake`;
          }
          break;
        case 'RandomPain':
          if (Array.isArray(e.affectedCards) && e.affectedCards.length) {
            line = `${indent}RandomPain -> ${e.affectedCards.map((a: any) => `${a.playableCardId} (${a.damage ?? a.value ?? 0})`).join(', ')}`;
          } else {
            line = `${indent}RandomPain target ${e.playableCardId ?? e.targetPlayableCardId} dmg:${e.damage ?? e.value ?? '-'} `;
          }
          break;
        case 'PlayCard':
        default:
          // generic fallback: show keys briefly
          line = `${indent}${e.eventType}`;
          if (e.playableCardId) line += ` card:${e.playableCardId}`;
          if (e.playerId) line += ` player:${e.playerId}`;
          break;
      }

      let result = line;
      if (e.events && Array.isArray(e.events) && e.events.length) {
        for (const child of e.events) {
          result += '\n' + summarize(child, depth + 1);
        }
      }
      return result;
    }

    return summarize(event, 0);
  }

  deleteAllEvents() {
    localStorage.removeItem('matchEvents');
  }

  private buildMermaidGraph(
    event: MatchEvent,
    graph: string,
    parentId?: string,
  ): string {
    const eventId = `${event.eventType}${Math.random().toString(36).substring(2, 9)}`;
    graph += `  class ${eventId}["${event.eventType}"] {\n${this.getEventyProperties(event)} }\n`;

    if (parentId) {
      graph += `  ${parentId} --> ${eventId}\n`;
    }
    if (event.events && event.events.length > 0) {
      event.events.forEach((childEvent) => {
        graph = this.buildMermaidGraph(childEvent, graph, eventId);
      });
    }
    return graph;
  }

  private getEventyProperties(event: any): string {
    let properties = '';
    for (const key in event) {
      if (key !== 'events') {
        if (typeof event[key] == 'string') {
          properties += `  ${key}: "${event[key]}"\n`;
        } else {
          properties += `  ${key}: ${event[key]}\n`;
        }
      }
    }
    return properties;
  }

  getEvent(eventId: number): MatchEventDebuggerWrapper {
    return this.getMatchEvents().find((event) => event.id === eventId)!;
  }

  exportEvent(eventId: number) {
    const event = this.getEvent(eventId);
    this.exportEvents([event]);
  }

  exportEvents(events: MatchEventDebuggerWrapper[]) {
    const blob = new Blob([JSON.stringify(events)], {
      type: 'application/json',
    });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `events.json`;
    a.click();
    window.URL.revokeObjectURL(url);
    a.remove();
  }

  importEvents(fileContent: string) {
    const events = JSON.parse(fileContent);
    events.forEach((event: MatchEventDebuggerWrapper) => {
      this.addMatchEventDebuggerWrapper(event);
    });
  }
}
