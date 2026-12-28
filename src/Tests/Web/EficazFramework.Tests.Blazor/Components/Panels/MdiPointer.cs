using AwesomeAssertions;
using Bunit;
using EficazFramework.Application;
using EficazFramework.Tests;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using NUnit.Framework;
using System.Collections.Generic;

namespace EficazFramework.Components.Panels;

/// <summary>
/// O ponteiro se move sobre o host o tempo todo: só o arrasto e o redimensionamento podem renderizar as janelas.
/// </summary>
[TestFixture]
public class MdiPointer : BunitTest
{
    private IRenderedComponent<MdiHost> _host = null!;
    private BlazorApplicationTarget _janela = null!;

    [SetUp]
    public void AbrirJanela()
    {
        ApplicationDefinition definicao = new() { Title = "Teste" };
        definicao.Targets["Blazor"] = new BlazorApplicationTarget
        {
            StartupUriOrType = typeof(ConteudoContador),
            InitialSize = new(600, 400)
        };
        ApplicationInstance app = ApplicationInstance.Create(definicao, 0);
        _janela = app.Blazor()!;
        _janela.OffsetX = 50;
        _janela.OffsetY = 60;
        _janela.Width = 600;
        _janela.Height = 400;

        _host = Context.Render<MdiHost>(parametros => parametros
            .Add(h => h.Breakpoint, MudBlazor.Breakpoint.None)
            .Add(h => h.ApplicationsSource, new List<ApplicationInstance> { app }));
        _host.WaitForElement(".ef-mdi-window");
    }

    [Test]
    public void MovimentoSemArrasto_NaoRenderizaAJanela()
    {
        int antes = Renderizacoes;

        for (int i = 0; i < 5; i++)
            Mover(10, 10);

        Renderizacoes.Should().Be(antes);
        Estilo.Should().Contain("left:50px").And.Contain("top:60px");
    }

    [Test]
    public void Arrasto_MoveAJanelaAteSoltar()
    {
        Pressionar(".ef-mdi-window > div");
        Mover(40, 20);
        Mover(5, -10);
        Estilo.Should().Contain("left:95px").And.Contain("top:70px");

        Soltar();
        int antes = Renderizacoes;
        Mover(100, 100);

        Renderizacoes.Should().Be(antes);
        Estilo.Should().Contain("left:95px").And.Contain("top:70px");
    }

    [Test]
    public void Redimensionamento_AlteraOTamanhoAteSoltar()
    {
        Pressionar(".ef-mdi-window");
        Mover(30, 15);
        Mover(-10, 5);
        Estilo.Should().Contain("width:620px").And.Contain("height:420px").And.Contain("left:50px");

        Soltar();
        int antes = Renderizacoes;
        Mover(100, 100);

        Renderizacoes.Should().Be(antes);
        Estilo.Should().Contain("width:620px").And.Contain("height:420px");
    }

    private int Renderizacoes => _host.FindComponent<ConteudoContador>().Instance.Renderizacoes;

    private string Estilo => _host.Find(".ef-mdi-window").GetAttribute("style")!;

    private void Pressionar(string seletor) =>
        _host.Find(seletor).TriggerEvent("onpointerdown", new PointerEventArgs { PointerType = "mouse", Button = 0 });

    private void Mover(double x, double y) =>
        _host.Find(".ef-mdi-host").TriggerEvent("onpointermove", new PointerEventArgs { MovementX = x, MovementY = y });

    private void Soltar() =>
        _host.Find(".ef-mdi-host").TriggerEvent("onpointerup", new PointerEventArgs());

    /// <summary>Recebe a janela em cascata, como as páginas hospedadas costumam fazer, e conta as próprias renderizações.</summary>
    public sealed class ConteudoContador : ComponentBase
    {
        [CascadingParameter] public MdiWindow? Janela { get; set; }

        public int Renderizacoes { get; private set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder) => Renderizacoes++;
    }
}
