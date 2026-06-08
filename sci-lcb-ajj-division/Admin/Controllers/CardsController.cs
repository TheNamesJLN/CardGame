using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Models;
using Models.Models.ViewModels;

namespace Super_Cartes_Infinies.Controllers
{
    [Authorize(Roles = "admin")]
    public class CardsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cards
        public async Task<IActionResult> Index()
        {
            return View(await _context.Cards
                .Include(c => c.CardPowers)
                .ThenInclude(cp => cp.Power)
                .OrderBy(c => c.Name)
                .ToListAsync());
        }

        // GET: Cards/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cards/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Attack,Health,Cost,ImageUrl,IsSpell")] Card card)
        {
            if (ModelState.IsValid)
            {
                _context.Add(card);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .Include(c => c.CardPowers)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (card == null)
            {
                return NotFound();
            }

            CardEditViewModel viewModel = await BuildEditViewModel(card);
            return View(viewModel);
        }

        // POST: Cards/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CardEditViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .Include(c => c.CardPowers)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (card == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    card.Name = viewModel.Name;
                    card.Attack = viewModel.Attack;
                    card.Health = viewModel.Health;
                    card.Cost = viewModel.Cost;
                    card.ImageUrl = viewModel.ImageUrl;
                    card.IsSpell = viewModel.IsSpell;

                    if (viewModel.SelectedPowerId.HasValue && viewModel.SelectedPowerId.Value > 0)
                    {
                        var existingPower = card.CardPowers.FirstOrDefault(cp => cp.PowerId == viewModel.SelectedPowerId.Value);
                        if (existingPower != null)
                        {
                            existingPower.Value = viewModel.SelectedPowerValue;
                        }
                        else
                        {
                            card.CardPowers.Add(new CardPower
                            {
                                CardId = card.Id,
                                PowerId = viewModel.SelectedPowerId.Value,
                                Value = viewModel.SelectedPowerValue
                            });
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Si un pouvoir a été sélectionné (ajout ou mise à jour), rester sur la vue Edit
                    if (viewModel.SelectedPowerId.HasValue && viewModel.SelectedPowerId.Value > 0)
                    {
                        return RedirectToAction(nameof(Edit), new { id = card.Id });
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CardExists(viewModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            var refreshedViewModel = await BuildEditViewModel(card);
            refreshedViewModel.Name = viewModel.Name;
            refreshedViewModel.Attack = viewModel.Attack;
            refreshedViewModel.Health = viewModel.Health;
            refreshedViewModel.Cost = viewModel.Cost;
            refreshedViewModel.ImageUrl = viewModel.ImageUrl;
            refreshedViewModel.SelectedPowerId = viewModel.SelectedPowerId;
            refreshedViewModel.SelectedPowerValue = viewModel.SelectedPowerValue;

            return View(refreshedViewModel);
        }

        // GET: Cards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .FirstOrDefaultAsync(m => m.Id == id);
            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card != null)
            {
                _context.Cards.Remove(card);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePower(int cardId, int powerId, bool returnToEdit = false)
        {
            var cardPower = await _context.Set<CardPower>()
                .FirstOrDefaultAsync(cp => cp.CardId == cardId && cp.PowerId == powerId);

            if (cardPower != null)
            {
                _context.Set<CardPower>().Remove(cardPower);
                await _context.SaveChangesAsync();
            }

            if (returnToEdit)
            {
                return RedirectToAction(nameof(Edit), new { id = cardId });
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<CardEditViewModel> BuildEditViewModel(Card card, IEnumerable<CardPowerEditViewModel>? postedPowers = null)
        {
            var allPowers = await _context.Set<Power>()
                .OrderBy(p => p.Id)
                .ToListAsync();

            // Filter out Earthquake and RandomPain powers for regular cards (only spells can have them)
            var availablePowers = card.IsSpell 
                ? allPowers 
                : allPowers.Where(p => p.Id != Power.EARTHQUAKE_ID && p.Id != Power.RANDOM_PAIN_ID).ToList();

            var cardPowers = card.CardPowers?.ToDictionary(cp => cp.PowerId, cp => cp.Value) ?? new Dictionary<int, int>();
            var postedPowersById = postedPowers?.ToDictionary(p => p.PowerId, p => p) ?? new Dictionary<int, CardPowerEditViewModel>();

            var viewModel = new CardEditViewModel
            {
                Id = card.Id,
                Name = card.Name,
                Attack = card.Attack,
                Health = card.Health,
                Cost = card.Cost,
                ImageUrl = card.ImageUrl,
                IsSpell = card.IsSpell,
                Powers = availablePowers.Select(power =>
                {
                    if (postedPowersById.TryGetValue(power.Id, out var postedPower))
                    {
                        postedPower.PowerLabel = GetPowerLabel(power.Id);
                        return postedPower;
                    }

                    return new CardPowerEditViewModel
                    {
                        PowerId = power.Id,
                        PowerLabel = GetPowerLabel(power.Id),
                        IsSelected = cardPowers.ContainsKey(power.Id),
                        Value = cardPowers.TryGetValue(power.Id, out var powerValue) ? powerValue : 0
                    };
                }).ToList()
            };

            return viewModel;
        }

        private static string GetPowerLabel(int powerId)
        {
            return powerId switch
            {
                Power.FIRST_STRIKE_ID => "First Strike",
                Power.THORNS_ID => "Thorns",
                Power.HEAL_ID => "Heal",
                Power.BACKSTAB_ID => "Backstab",
                Power.CHAOS_ID => "Chaos",
                Power.POISON_ID => "Poison",
                Power.STUNNED_ID => "Stunned",
                Power.EARTHQUAKE_ID => "Earthquake",
                Power.RANDOM_PAIN_ID => "Random Pain",
                Power.RAGE_ID => "Rage",
                _ => $"Power {powerId}"
            };
        }

        private bool CardExists(int id)
        {
            return _context.Cards.Any(e => e.Id == id);
        }
    }
}
