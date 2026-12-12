using System.Net;

namespace MudBlazor.Markdown.Tests.Components.MarkdownComponentTests;

public sealed class MarkdownComponentMathShould : MarkdownComponentTestsBase
{
	[Fact]
	public void RenderInline()
	{
		const string value = "$\\sqrt {2}$";

		const string expected =
			"""
			<article id:ignore class='mud-markdown-body'>
				<p class='mud-typography mud-typography-body1'><span class='mud-math' role='math'><span class='mud-math-sqrt'><span class='mud-math-surd'>√</span><span class='mud-math-radicand'><span class='mud-math-mn'>2</span></span></span></span></p>
			</article>
			""";

		using var fixture = CreateFixture(value);
		fixture.MarkupMatches(expected);
	}

	[Theory]
	[InlineData("ax^2", "<span class='mud-math-mi'>a</span><span class='mud-math-scripts'><span class='mud-math-mi'>x</span><span class='mud-math-sup'><span class='mud-math-mn'>2</span></span></span>")]
	[InlineData("x^2_i", "<span class='mud-math-scripts'><span class='mud-math-mi'>x</span><span class='mud-math-subsup'><span class='mud-math-sup'><span class='mud-math-mn'>2</span></span><span class='mud-math-sub'><span class='mud-math-mi'>i</span></span></span></span>")]
	[InlineData("f''", "<span class='mud-math-scripts'><span class='mud-math-mi'>f</span><span class='mud-math-sup'>′′</span></span>")]
	[InlineData("x = \\frac12", "<span class='mud-math-mi'>x</span><span class='mud-math-op'>=</span><span class='mud-math-frac'><span class='mud-math-num'><span class='mud-math-mn'>1</span></span><span class='mud-math-den'><span class='mud-math-mn'>2</span></span></span>")]
	[InlineData("\\sqrt[3]{x}", "<span class='mud-math-sqrt'><span class='mud-math-index'><span class='mud-math-mn'>3</span></span><span class='mud-math-surd'>√</span><span class='mud-math-radicand'><span class='mud-math-mi'>x</span></span></span>")]
	[InlineData(@"\left( a \right)^2", "<span class='mud-math-scripts'><span class='mud-math-fenced'><span class='mud-math-fence'>(</span><span class='mud-math-row'><span class='mud-math-mi'>a</span></span><span class='mud-math-fence'>)</span></span><span class='mud-math-sup'><span class='mud-math-mn'>2</span></span></span>")]
	[InlineData("\\sum_i x", "<span class='mud-math-scripts'><span class='mud-math-largeop'>∑</span><span class='mud-math-sub'><span class='mud-math-mi'>i</span></span></span><span class='mud-math-mi'>x</span>")]
	[InlineData("\\sin x", "<span class='mud-math-fn'>sin</span><span class='mud-math-mi'>x</span>")]
	[InlineData("\\mathbb{R}", "<span class='mud-math-mn'>ℝ</span>")]
	[InlineData("\\text{if } a < b", "<span class='mud-math-text'>if </span><span class='mud-math-mi'>a</span><span class='mud-math-op'>&lt;</span><span class='mud-math-mi'>b</span>")]
	[InlineData("\\unknown", "<span class='mud-math-error'>\\unknown</span>")]
	[InlineData("\\therefore a \\leq b", "<span class='mud-math-op'>∴</span><span class='mud-math-mi'>a</span><span class='mud-math-op'>≤</span><span class='mud-math-mi'>b</span>")]
	[InlineData("a \\because b", "<span class='mud-math-mi'>a</span><span class='mud-math-op'>∵</span><span class='mud-math-mi'>b</span>")]
	[InlineData("a \\lt b \\gt c", "<span class='mud-math-mi'>a</span><span class='mud-math-op'>&lt;</span><span class='mud-math-mi'>b</span><span class='mud-math-op'>&gt;</span><span class='mud-math-mi'>c</span>")]
	[InlineData("a \\leqslant b \\ngeq c", "<span class='mud-math-mi'>a</span><span class='mud-math-op'>⩽</span><span class='mud-math-mi'>b</span><span class='mud-math-op'>≱</span><span class='mud-math-mi'>c</span>")]
	[InlineData("A \\subsetneq B", "<span class='mud-math-mi'>A</span><span class='mud-math-op'>⊊</span><span class='mud-math-mi'>B</span>")]
	[InlineData("a \\odot b", "<span class='mud-math-mi'>a</span><span class='mud-math-op'>⊙</span><span class='mud-math-mi'>b</span>")]
	[InlineData("\\angle \\triangle \\varnothing \\nexists \\complement", "<span class='mud-math-mn'>∠</span><span class='mud-math-mn'>△</span><span class='mud-math-mn'>∅</span><span class='mud-math-mn'>∄</span><span class='mud-math-mn'>∁</span>")]
	[InlineData("a \\cdotp b", "<span class='mud-math-mi'>a</span><span class='mud-math-mo'>·</span><span class='mud-math-mi'>b</span>")]
	[InlineData("A \\Longrightarrow B", "<span class='mud-math-mi'>A</span><span class='mud-math-op'>⟹</span><span class='mud-math-mi'>B</span>")]
	[InlineData("A \\hookrightarrow B", "<span class='mud-math-mi'>A</span><span class='mud-math-op'>↪</span><span class='mud-math-mi'>B</span>")]
	[InlineData("\\updownarrow", "<span class='mud-math-mo'>↕</span>")]
	[InlineData(@"\left\lvert x \right\rvert", "<span class='mud-math-fenced'><span class='mud-math-fence'>|</span><span class='mud-math-row'><span class='mud-math-mi'>x</span></span><span class='mud-math-fence'>|</span></span>")]
	[InlineData(@"\lVert x \rVert", "<span class='mud-math-mo'>‖</span><span class='mud-math-mi'>x</span><span class='mud-math-mo'>‖</span>")]
	[InlineData(@"\bigl( x \bigr)^2", "<span class='mud-math-mo'>(</span><span class='mud-math-mi'>x</span><span class='mud-math-scripts'><span class='mud-math-mo'>)</span><span class='mud-math-sup'><span class='mud-math-mn'>2</span></span></span>")]
	[InlineData(@"\Big[ x \Bigm| y \Biggr]", "<span class='mud-math-mo'>[</span><span class='mud-math-mi'>x</span><span class='mud-math-mo'>|</span><span class='mud-math-mi'>y</span><span class='mud-math-mo'>]</span>")]
	[InlineData(@"\displaystyle\textstyle x", "<span class='mud-math-mi'>x</span>")]
	[InlineData(@"\sum\limits_i x", "<span class='mud-math-limits'><span class='mud-math-largeop'>∑</span><span class='mud-math-under'><span class='mud-math-mi'>i</span></span></span><span class='mud-math-mi'>x</span>")]
	[InlineData(@"\sum\nolimits_i x", "<span class='mud-math-scripts'><span class='mud-math-largeop'>∑</span><span class='mud-math-sub'><span class='mud-math-mi'>i</span></span></span><span class='mud-math-mi'>x</span>")]
	public void RenderElements(string tex, string html)
	{
		var value = "$" + tex + "$";

		var expected =
			$"""
			<article id:ignore class='mud-markdown-body'>
				<p class='mud-typography mud-typography-body1'><span class='mud-math' role='math'>{html}</span></p>
			</article>
			""";

		using var fixture = CreateFixture(value);
		fixture.MarkupMatches(expected);
	}

	[Fact]
	public void RenderLimitsInBlock()
	{
		const string value = "$$\\sum_{i=1}^n i$$";

		const string expected =
			"""
			<article id:ignore class='mud-markdown-body'>
				<p class='mud-typography mud-typography-body1'><span class='mud-math mud-math-block' role='math'><span class='mud-math-limits'><span class='mud-math-over'><span class='mud-math-mi'>n</span></span><span class='mud-math-largeop'>∑</span><span class='mud-math-under'><span class='mud-math-mi'>i</span><span class='mud-math-op'>=</span><span class='mud-math-mn'>1</span></span></span><span class='mud-math-mi'>i</span></span></p>
			</article>
			""";

		using var fixture = CreateFixture(value);
		fixture.MarkupMatches(expected);
	}

	[Theory]
	// symbols
	[InlineData("therefore", "op", "∴")]
	[InlineData("because", "op", "∵")]
	[InlineData("lt", "op", "<")]
	[InlineData("gt", "op", ">")]
	[InlineData("leqslant", "op", "⩽")]
	[InlineData("geqslant", "op", "⩾")]
	[InlineData("nleq", "op", "≰")]
	[InlineData("ngeq", "op", "≱")]
	[InlineData("dagger", "op", "†")]
	[InlineData("ddagger", "op", "‡")]
	[InlineData("angle", "mn", "∠")]
	[InlineData("triangle", "mn", "△")]
	[InlineData("varnothing", "mn", "∅")]
	[InlineData("nexists", "mn", "∄")]
	[InlineData("complement", "mn", "∁")]
	[InlineData("subsetneq", "op", "⊊")]
	[InlineData("supsetneq", "op", "⊋")]
	[InlineData("odot", "op", "⊙")]
	[InlineData("ominus", "op", "⊖")]
	[InlineData("oslash", "op", "⊘")]
	[InlineData("dotsb", "mo", "⋯")]
	[InlineData("dotsc", "mo", "…")]
	[InlineData("cdotp", "mo", "·")]
	// arrows
	[InlineData("longrightarrow", "op", "⟶")]
	[InlineData("longleftarrow", "op", "⟵")]
	[InlineData("Longrightarrow", "op", "⟹")]
	[InlineData("Longleftarrow", "op", "⟸")]
	[InlineData("longleftrightarrow", "op", "⟷")]
	[InlineData("Longleftrightarrow", "op", "⟺")]
	[InlineData("hookrightarrow", "op", "↪")]
	[InlineData("updownarrow", "mo", "↕")]
	[InlineData("nearrow", "op", "↗")]
	[InlineData("searrow", "op", "↘")]
	// delimiters
	[InlineData("lvert", "mo", "|")]
	[InlineData("rvert", "mo", "|")]
	[InlineData("lVert", "mo", "‖")]
	[InlineData("rVert", "mo", "‖")]
	public void RenderSymbols(string command, string cssClass, string symbol)
	{
		var encoded = WebUtility.HtmlEncode(symbol);
		AssertMath("\\" + command, $"<span class='mud-math-{cssClass}'>{encoded}</span>");
	}

	[Theory]
	[InlineData("big")]
	[InlineData("Big")]
	[InlineData("bigg")]
	[InlineData("Bigg")]
	[InlineData("bigl")]
	[InlineData("Bigl")]
	[InlineData("biggl")]
	[InlineData("Biggl")]
	[InlineData("bigr")]
	[InlineData("Bigr")]
	[InlineData("biggr")]
	[InlineData("Biggr")]
	[InlineData("bigm")]
	[InlineData("Bigm")]
	[InlineData("biggm")]
	[InlineData("Biggm")]
	public void IgnoreDelimiterSizes(string command) =>
		AssertMath("\\" + command + "( x", "<span class='mud-math-mo'>(</span><span class='mud-math-mi'>x</span>");

	[Theory]
	[InlineData("displaystyle")]
	[InlineData("textstyle")]
	[InlineData("limits")]
	[InlineData("nolimits")]
	public void IgnoreStyleSwitches(string command) =>
		AssertMath("a \\" + command + " b", "<span class='mud-math-mi'>a</span><span class='mud-math-mi'>b</span>");

	[Theory]
	[InlineData("liminf", "lim inf")]
	[InlineData("limsup", "lim sup")]
	[InlineData("bmod", "mod")]
	[InlineData("mod", "mod")]
	public void RenderNamedOperators(string command, string name) =>
		AssertMath("a \\" + command + " b", $"<span class='mud-math-mi'>a</span><span class='mud-math-fn'>{name}</span><span class='mud-math-mi'>b</span>");

	[Fact]
	public void RenderLimitsOfLiminfInBlock() =>
		AssertMath(
			"\\liminf_{n} a",
			"<span class='mud-math-limits'><span class='mud-math-fn'>lim inf</span><span class='mud-math-under'><span class='mud-math-mi'>n</span></span></span><span class='mud-math-mi'>a</span>",
			delimiter: "$$",
			block: true);

	[Fact]
	public void RenderPmod() =>
		AssertMath(
			"a \\equiv b \\pmod{n}",
			"<span class='mud-math-mi'>a</span><span class='mud-math-op'>≡</span><span class='mud-math-mi'>b</span><span class='mud-math-fenced'><span class='mud-math-fence'>(</span><span class='mud-math-fn'>mod</span><span class='mud-math-space' style='margin-left:0.25em'></span><span class='mud-math-row'><span class='mud-math-mi'>n</span></span><span class='mud-math-fence'>)</span></span>");

	[Theory]
	[InlineData("overset")]
	[InlineData("stackrel")]
	public void RenderOverset(string command) =>
		AssertMath(
			"\\" + command + "{!}{=}",
			"<span class='mud-math-limits'><span class='mud-math-over'><span class='mud-math-mo'>!</span></span><span class='mud-math-row'><span class='mud-math-op'>=</span></span></span>");

	[Fact]
	public void RenderUnderset() =>
		AssertMath(
			"\\underset{n}{x}",
			"<span class='mud-math-limits'><span class='mud-math-row'><span class='mud-math-mi'>x</span></span><span class='mud-math-under'><span class='mud-math-mi'>n</span></span></span>");

	[Fact]
	public void RenderNot() =>
		AssertMath("a \\not\\in b", "<span class='mud-math-mi'>a</span><span class='mud-math-not'><span class='mud-math-op'>∈</span></span><span class='mud-math-mi'>b</span>");

	[Fact]
	public void RenderBoxed() =>
		AssertMath("\\boxed{x + 1}", "<span class='mud-math-boxed'><span class='mud-math-mi'>x</span><span class='mud-math-op'>+</span><span class='mud-math-mn'>1</span></span>");

	[Fact]
	public void RenderCancel() =>
		AssertMath("\\cancel{x}", "<span class='mud-math-cancel'><span class='mud-math-mi'>x</span></span>");

	[Theory]
	[InlineData("red")]
	[InlineData("#ff0000")]
	public void RenderTextColor(string color) =>
		AssertMath(
			"\\textcolor{" + color + "}{x}",
			$"<span class='mud-math-row' style='color:{color}'><span class='mud-math-row'><span class='mud-math-mi'>x</span></span></span>");

	[Theory]
	[InlineData("red;background:url(x)")]
	[InlineData("")]
	[InlineData("#")]
	public void IgnoreUnsafeTextColor(string color) =>
		AssertMath(
			"\\textcolor{" + color + "}{x}",
			"<span class='mud-math-row'><span class='mud-math-row'><span class='mud-math-mi'>x</span></span></span>");

	[Fact]
	public void ConsumeColorArgument() =>
		AssertMath("\\color{red} x", "<span class='mud-math-mi'>x</span>");

	[Theory]
	[InlineData("\\overset{a}{b}^2")]
	[InlineData("\\underset{a}{b}_2")]
	[InlineData("\\textcolor{red}{b}^2")]
	[InlineData("\\pmod{n}^2")]
	[InlineData("\\boxed{b}^2")]
	public void RenderScriptsOfStructures(string tex)
	{
		using var fixture = CreateFixture("$" + tex + "$");
		Assert.DoesNotContain("mud-math-error", fixture.Markup);
		Assert.Contains("mud-math-scripts", fixture.Markup);
	}

	private void AssertMath(string tex, string html, string delimiter = "$", bool block = false)
	{
		var cssClass = block ? "mud-math mud-math-block" : "mud-math";
		var expected =
			$"""
			<article id:ignore class='mud-markdown-body'>
				<p class='mud-typography mud-typography-body1'><span class='{cssClass}' role='math'>{html}</span></p>
			</article>
			""";

		using var fixture = CreateFixture(delimiter + tex + delimiter);
		fixture.MarkupMatches(expected);
	}

	[Fact]
	public void RenderNoLimitsInBlock()
	{
		const string value = "$$\\sum\\nolimits_i^n i$$";

		const string expected =
			"""
			<article id:ignore class='mud-markdown-body'>
				<p class='mud-typography mud-typography-body1'><span class='mud-math mud-math-block' role='math'><span class='mud-math-scripts'><span class='mud-math-largeop'>∑</span><span class='mud-math-subsup'><span class='mud-math-sup'><span class='mud-math-mi'>n</span></span><span class='mud-math-sub'><span class='mud-math-mi'>i</span></span></span></span><span class='mud-math-mi'>i</span></span></p>
			</article>
			""";

		using var fixture = CreateFixture(value);
		fixture.MarkupMatches(expected);
	}

	[Fact]
	public void RenderBlock()
	{
		const string value = "$$\\sqrt {2}$$";

		const string expected =
			"""
			<article id:ignore class='mud-markdown-body'>
				<p class='mud-typography mud-typography-body1'><span class='mud-math mud-math-block' role='math'><span class='mud-math-sqrt'><span class='mud-math-surd'>√</span><span class='mud-math-radicand'><span class='mud-math-mn'>2</span></span></span></span></p>
			</article>
			""";

		using var fixture = CreateFixture(value);
		fixture.MarkupMatches(expected);
	}
}
