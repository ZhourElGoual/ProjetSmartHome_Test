
using Microsoft.AspNetCore.Mvc;
using Moq;
using pfa__.net.Controllers;
using pfa__.net.DTO;
using pfa__.net.Models;
using pfa__.net.Repositories;
using Xunit;

namespace pfa__.net.Tests.Unit;

public class ConditionsControllerTests
{
    private readonly Mock<IConditionRepository> _conditionMock;
    private readonly Mock<IRegleRepository> _regleMock;
    private readonly ConditionsController _controller;

    public ConditionsControllerTests()
    {
        _conditionMock = new Mock<IConditionRepository>();
        _regleMock = new Mock<IRegleRepository>();

        _controller = new ConditionsController(
            _conditionMock.Object,
            _regleMock.Object);
    }

    private static ConditionHistorique CreateCondition(
        int id = 1,
        int idRegle = 10,
        string valeur = "On")
    {
        return new ConditionHistorique
        {
            Id = id,
            IdRegle = idRegle,
            Valeur = valeur,
            DateHeure = DateTime.Now,
            Source = "manuel",
            Regle = new Regle
            {
                IdRegle = idRegle,
                IdEquipement = 5,
                HeureDebut = "08:00:00",
                HeureFin = "18:00:00"
            }
        };
    }

    // ---------- GET ALL ----------

    [Fact]
    public async Task GetAll_RetourneToutesLesConditions()
    {
        var conditions = new List<ConditionHistorique>
        {
            CreateCondition(1),
            CreateCondition(2, 10, "Off")
        };

        _conditionMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(conditions);

        var result = await _controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(2, Assert.IsAssignableFrom<IEnumerable<ConditionDto>>(ok.Value).Count());

        _conditionMock.Verify(r => r.GetAllAsync(), Times.Once);
    }

    // ---------- GET BY REGLE ----------

    [Fact]
    public async Task GetByRegle_RetourneLesConditionsDeLaRegle()
    {
        _conditionMock
            .Setup(r => r.GetByRegleIdAsync(10))
            .ReturnsAsync(new List<ConditionHistorique>
            {
                CreateCondition(1, 10)
            });

        var result = await _controller.GetByRegle(10);

        var ok = Assert.IsType<OkObjectResult>(result);
        var liste = Assert.IsAssignableFrom<IEnumerable<ConditionDto>>(ok.Value);

        Assert.Single(liste);
        _conditionMock.Verify(r => r.GetByRegleIdAsync(10), Times.Once);
    }

    // ---------- GET BY EQUIPEMENT ----------

    [Fact]
    public async Task GetByEquipement_RetourneLesConditionsDeLEquipement()
    {
        _conditionMock
            .Setup(r => r.GetByEquipementIdAsync(5))
            .ReturnsAsync(new List<ConditionHistorique>
            {
                CreateCondition()
            });

        var result = await _controller.GetByEquipement(5);

        var ok = Assert.IsType<OkObjectResult>(result);
        var liste = Assert.IsAssignableFrom<IEnumerable<ConditionDto>>(ok.Value);

        Assert.Single(liste);
        _conditionMock.Verify(r => r.GetByEquipementIdAsync(5), Times.Once);
    }

    // ---------- GET BY ID ----------

    [Fact]
    public async Task GetById_QuandExiste_RetourneOk()
    {
        var condition = CreateCondition();

        _conditionMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(condition);

        var result = await _controller.GetById(1);

        Assert.IsType<OkObjectResult>(result);
        _conditionMock.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetById_QuandInexistante_RetourneNotFound()
    {
        _conditionMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((ConditionHistorique?)null);

        var result = await _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result);
    }

    // ---------- CREATE ----------

    [Fact]
    public async Task Create_QuandRegleExiste_CreeLaCondition()
    {
        var regle = new Regle
        {
            IdRegle = 10,
            IdEquipement = 5
        };

        var condition = CreateCondition();

        _regleMock
            .Setup(r => r.GetByEquipementIdAsync(5))
            .ReturnsAsync(new List<Regle> { regle });

        _conditionMock
            .Setup(r => r.CreateAsync(It.IsAny<ConditionHistorique>()))
            .ReturnsAsync(condition);

        _conditionMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(condition);

        var dto = new ConditionCreateDto
        {
            IdEquipement = 5,
            Valeur = "On"
        };

        var result = await _controller.Create(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result);

        Assert.Equal(nameof(ConditionsController.GetById), created.ActionName);

        _conditionMock.Verify(r => r.CreateAsync(
            It.Is<ConditionHistorique>(c =>
                c.IdRegle == 10 &&
                c.Valeur == "On" &&
                c.Source == "manuel")),
            Times.Once);
    }

    [Fact]
    public async Task Create_QuandAucuneRegleExiste_RetourneBadRequest()
    {
        _regleMock
            .Setup(r => r.GetByEquipementIdAsync(5))
            .ReturnsAsync(new List<Regle>());

        var dto = new ConditionCreateDto
        {
            IdEquipement = 5,
            Valeur = "On"
        };

        var result = await _controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(result);

        _conditionMock.Verify(
            r => r.CreateAsync(It.IsAny<ConditionHistorique>()),
            Times.Never);
    }

    [Fact]
    public async Task Create_QuandModelStateInvalide_RetourneBadRequest()
    {
        _controller.ModelState.AddModelError("Valeur", "Valeur invalide");

        var dto = new ConditionCreateDto
        {
            IdEquipement = 5,
            Valeur = "On"
        };

        var result = await _controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(result);

        _regleMock.Verify(
            r => r.GetByEquipementIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    // ---------- DELETE ----------

    [Fact]
    public async Task Delete_QuandExiste_RetourneNoContent()
    {
        _conditionMock
            .Setup(r => r.DeleteAsync(1))
            .ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
        _conditionMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task Delete_QuandInexistante_RetourneNotFound()
    {
        _conditionMock
            .Setup(r => r.DeleteAsync(999))
            .ReturnsAsync(false);

        var result = await _controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
