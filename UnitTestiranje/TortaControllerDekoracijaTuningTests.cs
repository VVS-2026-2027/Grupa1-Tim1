using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BentoLab.Controllers;

namespace UnitTestiranje
{
    // Isti white box testovi (svih 56 slučajeva) pokreću se nad svakom verzijom metode nakon code tuninga.
    // Ako svi prolaze, ponašanje je ostalo isto.

    [TestClass]
    public class Dekoracija1_WhiteBoxTests : TortaControllerDekoracijaWhiteBoxTests
    {
        protected override IActionResult Pozovi(TortaController controller, List<string>? ukrasi, string? slag, string? dodaci)
        {
            return controller.Dekoracija1(ukrasi!, slag!, dodaci!, "");
        }
    }

    [TestClass]
    public class Dekoracija2_WhiteBoxTests : TortaControllerDekoracijaWhiteBoxTests
    {
        protected override IActionResult Pozovi(TortaController controller, List<string>? ukrasi, string? slag, string? dodaci)
        {
            return controller.Dekoracija2(ukrasi!, slag!, dodaci!, "");
        }
    }

    [TestClass]
    public class Dekoracija3_WhiteBoxTests : TortaControllerDekoracijaWhiteBoxTests
    {
        protected override IActionResult Pozovi(TortaController controller, List<string>? ukrasi, string? slag, string? dodaci)
        {
            return controller.Dekoracija3(ukrasi!, slag!, dodaci!, "");
        }
    }
}
