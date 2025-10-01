using Microsoft.AspNetCore.Mvc;
using System;

public class VeiculoController : Controller
{
    public IActionResult Cadastro()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastro(VeiculoViewModel model)
    {
        // Validação customizada para AnoModelo
        if (model.AnoModelo < model.AnoFabricacao)
        {
            ModelState.AddModelError("AnoModelo", "Ano do modelo não pode ser menor que o ano de fabricação");
        }

        if (model.AnoModelo > DateTime.Now.Year + 1)
        {
            ModelState.AddModelError("AnoModelo", "Ano do modelo não pode ser maior que o ano atual + 1");
        }

        if (ModelState.IsValid)
        {
            // Simula o cadastro no banco de dados
            PlacaUnicaAttribute.AdicionarPlaca(model.Placa);
            
            TempData["Sucesso"] = "Veículo cadastrado com sucesso!";
            return RedirectToAction(nameof(Cadastro));
        }

        return View(model);
    }
}