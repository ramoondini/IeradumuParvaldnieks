
using IeradumuParvaldnieks.Domain.Entities;
using IeradumuParvaldnieks.Domain.Enums;
using IeradumuParvaldnieks.Web.Services;
using IeradumuParvaldnieks.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace IeradumuParvaldnieks.Web.Controllers
{
    public class IeradumiController : Controller
    {
        private readonly IeradumuApiService apiService;

        public IeradumiController(IeradumuApiService apiService)
        {
            this.apiService = apiService;
        }

        // Ielade un parada aktivus ieradumus
        public async Task<IActionResult> Index()
        {
            try
            {
                var ieradumi = await apiService.IegutVisuAsync("user1");

                var aktivie = ieradumi
                    .Where(i => i.Statuss == IeradumaStatuss.Aktivs)
                    .ToList();

                return View(aktivie);
            }
            catch (HttpRequestException)
            {
                ViewBag.Kluda = "Neizdevās savienoties ar API serveri.";
                return View(new List<Ieradums>());
            }
            catch (TaskCanceledException)
            {
                ViewBag.Kluda = "API serveris neatbild.";
                return View(new List<Ieradums>());
            }
        }

        //Parada izveleta ieraduma detalas
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var ieradums = await apiService.IegutPecIdAsync(id);
                if (ieradums == null)
                    return NotFound();
                return View(ieradums);

            }
            catch (HttpRequestException)
            {
                return RedirectToAction(nameof(Index));
            }
            catch (TaskCanceledException)
            {
                return RedirectToAction(nameof(Index));
            }

        }

        //Parada jaunu ieraduma formu
        [HttpGet]
        public IActionResult Create()
        {
            return View(new IeradumaIzveidesModelis());
        }

        //Saglaba jaunu ieradumu caur API
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IeradumaIzveidesModelis modelis)
        {
            if(!ModelState.IsValid)
                return View(modelis);

            try
            {
                var Ieradums = new Ieradums
                {
                    Id = Guid.NewGuid(),
                    LietotajaId = "user1",
                    Nosaukums = modelis.Nosaukums.Trim(),
                    Apraksts = modelis.Apraksts,
                    Statuss = IeradumaStatuss.Aktivs,
                    Izveidots = DateTime.Now,
                    Atjauninats = DateTime.Now,
                    Atkartosana = new Atkartosana
                    {
                        Biezums = modelis.Biezums,
                        Intervals = 1
                    }
                };

                await apiService.IzveidotAsync(Ieradums);

                TempData["Pazinojums"] = "Ieradums veiksmīgi izveidots.";
                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Neizdevās saglabāt ieradumu API serverī.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError("", "API serveris neatbild.");
            }
            
            return View(modelis);
        }

        //Parāda ieraduma labošanas formu
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var ieradums = await apiService.IegutPecIdAsync(id);

                if (ieradums == null)
                    return NotFound();

                var modelis = new IeradumaLabosanasModelis
                {
                    Id = ieradums.Id,
                    Nosaukums = ieradums.Nosaukums,
                    Apraksts = ieradums.Apraksts,
                    Biezums = ieradums.Atkartosana?.Biezums ?? default
                };

                return View(modelis);
            }
            
            catch (HttpRequestException)
            {
                TempData["Kļūda"] = "Neizdevās iegūt ieradumu API serverī.";
                return RedirectToAction(nameof(Index));
            }
            catch (TaskCanceledException)
            {
                TempData["Kļūda"] = "API serveris neatbild.";
                return RedirectToAction(nameof(Index));
            }
        }

        //Saglabā ieraduma labojumus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(IeradumaLabosanasModelis modelis)
        {
            if (string.IsNullOrWhiteSpace(modelis.Nosaukums))
                ModelState.AddModelError(nameof(modelis.Nosaukums), "Ievadi ieraduma nosaukumu.");

            if (!ModelState.IsValid)
                return View(modelis);

            try
            {
                var ieradums = await apiService.IegutPecIdAsync(modelis.Id);

                if (ieradums == null)
                    return NotFound();

                ieradums.Nosaukums = modelis.Nosaukums.Trim();
                ieradums.Apraksts = modelis.Apraksts;
                if (ieradums.Atkartosana != null)
                {
                    ieradums.Atkartosana.Biezums = modelis.Biezums;
                }

                await apiService.labotAsync(ieradums.Id, ieradums);

                TempData["Pazinojums"] = "Ieradums veiksmīgi labots.";
                return RedirectToAction(nameof(Index));
            }

            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Neizdevās saglabāt labpojumus API serverī.");

            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError("", "API serveris neatbild.");
            }

            return View(modelis);

        }

        //Arhivē izvēlēto ieradumu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Arhivet(Guid id)
        {
            try
            {
                await apiService.ArhivetAsync(id);
                TempData["Pazinojums"] = "Ieradums veiksmīgi arhivēts.";
            }
            catch (HttpRequestException)
            {
                TempData["Kļūda"] = "Neizdevās arhivēt ieradumu API serverī.";
            }
            catch (TaskCanceledException)
            {
                TempData["Kļūda"] = "API serveris neatbild.";
            }
            return RedirectToAction(nameof(Index));
        }

        //Parāda arhivēto ieradumu sarakstu
        [HttpGet]
        public async Task<IActionResult> Arhivetie()
        {
            try
            {
                var ieradumi = await apiService.IegutVisuAsync("user1");
                var arhivetie = ieradumi
                    .Where(i => i.Statuss == IeradumaStatuss.Arhivets)
                    .ToList();
                return View(arhivetie);

            }
            catch (HttpRequestException)
            {
                ViewBag.Kluda = "Neizdevās savienoties ar API serveri.";
            }
            catch (TaskCanceledException)
            {
                ViewBag.Kluda = "API serveris neatbild.";
            }

            return View(new List<Ieradums>());
        }

        //Atjauno arhivētu ieradumu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Atjaunot(Guid id)
        {
            try
            {
                await apiService.AtjaunotAsync(id);
                TempData["Paziņojums"] = "Ieradums veiksmīgi atjaunots.";
            }
            catch (HttpRequestException)
            {
                TempData["Kļūda"] = "Neizdevās atjaunot ieradumu API serverī.";
            }
            catch (TaskCanceledException)
            {
                TempData["Kļūda"] = "API serveris neatbild.";
            }
            return RedirectToAction(nameof(Arhivetie));
        }

        //Atzimē ieradumu kā izpildītu šodien
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtzimetIzpildi(Guid id)
        {
            try
            {
                await apiService.AtzimetIzpildiAsync(id, DateTime.Today);
                TempData["Paziņojums"] = "Ieradums veiksmīgi izpildīts.";
            }
            catch (HttpRequestException)
            {
                TempData["Kļūda"] = "Neizdevās atzīmēt ieradumu kā izpildītu API serverī, iespējams ieradums ir jau izpildīts.";
            }
            catch (TaskCanceledException)
            {
                TempData["Kļūda"] = "API serveris neatbild.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
