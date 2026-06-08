using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Models.Models;
using Models.Models.Dtos;
using WebApi.Combat;
using WebApi.Services;

namespace WebApi.Hubs;

[Authorize]
public class MatchHub : Hub
{
    private readonly MatchesService _matchesService;
    private readonly PlayersService _playersService;
    public MatchHub(PlayersService playersService, MatchesService matchesService)
    {
        _playersService = playersService;
        _matchesService = matchesService;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await _matchesService.StopJoiningMatch(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinMatch()
    {
        string userId = Context.UserIdentifier!;
        JoiningMatchData? joiningMatchData = await _matchesService.JoinMatch(userId, Context.ConnectionId, null);

        if (joiningMatchData == null)
        {
            await Clients.Caller.SendAsync("WaitingForOpponent");
            return;
        }

        string groupname = joiningMatchData.Match.Id.ToString();

        await Groups.AddToGroupAsync(Context.ConnectionId, groupname);


        if (!joiningMatchData.IsStarted)
        {
            await Groups.AddToGroupAsync(joiningMatchData.OtherPlayerConnectionId, groupname);

            await Clients.Caller.SendAsync("MatchStarted", joiningMatchData, joiningMatchData.PlayerB.Id);
            await Clients.Client(joiningMatchData.OtherPlayerConnectionId).SendAsync("MatchStarted", joiningMatchData, joiningMatchData.PlayerA.Id);

            string starterUserId = joiningMatchData.Match.IsPlayerATurn ? joiningMatchData.Match.UserAId : joiningMatchData.Match.UserBId;
            StartMatchEvent startEvent = await _matchesService.StartMatch(starterUserId, joiningMatchData.Match);

            await Clients.Group(groupname).SendAsync("ReceiveEvent", startEvent);
        }
        else
        {
            Player currentPlayer = _playersService.GetPlayerFromUserId(userId);
            await Clients.Caller.SendAsync("MatchStarted", joiningMatchData, currentPlayer.Id);
        }
    }

    public async Task StopJoiningMatch()
    {
        await _matchesService.StopJoiningMatch(Context.ConnectionId);
    }

    public async Task EndTurn(int matchId)
    {
        string userId = Context.UserIdentifier!;
        PlayerEndTurnEvent endTurnEvent = await _matchesService.EndTurn(userId, matchId);

        await Clients.Group(matchId.ToString()).SendAsync("ReceiveEvent", endTurnEvent);
    }

    public async Task Surrender(int matchId)
    {
        string userId = Context.UserIdentifier!;
        SurrenderEvent surrenderEvent = await _matchesService.Surrender(userId, matchId);

        await Clients.OthersInGroup(matchId.ToString()).SendAsync("OpponentSurrendered", surrenderEvent);
    }

    public async Task PlayCard(int matchId, int playableCardId)
    {
        string userId = Context.UserIdentifier!;
        PlayCardEvent playCardEvent = await _matchesService.PlayCard(userId, matchId, playableCardId);

        await Clients.Group(matchId.ToString()).SendAsync("ReceiveEvent", playCardEvent);
    }

    public async Task RejoinMatch(int matchId)
    {
        string userId = Context.UserIdentifier!;
        JoiningMatchData matchData = await _matchesService.GetMatchData(matchId);

        // sécurité logique: un joueur ne peut rejoin que ses matchs
        if (matchData.Match.UserAId != userId && matchData.Match.UserBId != userId)
            throw new HubException("Vous n'êtes pas un joueur de ce match.");

        await Groups.AddToGroupAsync(Context.ConnectionId, matchId.ToString());

        Player currentPlayer = _playersService.GetPlayerFromUserId(userId);
        await Clients.Caller.SendAsync("MatchStarted", matchData, currentPlayer.Id);
    }
}