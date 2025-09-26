namespace hi.Apps;

[App(icon: Icons.Sparkles, title: "Hello Ivy!")]
public class HelloApp : ViewBase
{
    public override object? Build()
    {
        var counter = this.UseState(0);
        var theme = this.UseState("🌞 Light Mode");

        return Layout.Center()
               | new Card(
                   Layout.Vertical().Gap(8).Padding(4)
                   | Text.H1("🌐 Hello, Ivy Framework!")
                   | Text.Block("This is a custom Hello World app built with pure C#.")
                   | new Separator()

                   // Counter demo
                   | Text.H3($"You've clicked {counter.Value} times")
                   | new Button("Click Me 🚀", () => counter.Value++)
                   | new Separator()

                   // Theme switch demo
                   | Text.H3($"Current Theme: {theme.Value}")
                   | new Button("Switch Theme", () =>
                   {
                       theme.Value = theme.Value.Contains("Light")
                           ? "🌙 Dark Mode"
                           : "🌞 Light Mode";
                   })
                   | new Separator()

                   | Text.Markdown("⭐ Don't forget to check out [Ivy on GitHub](https://github.com/Ivy-Interactive/Ivy-Framework)")
                 )
                 .Width(Size.Units(120).Max(500));
    }
}
