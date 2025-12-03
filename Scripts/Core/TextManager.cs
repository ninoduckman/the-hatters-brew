using Godot;
using System;

public static class Dialogue
{
    private static string[] lines;
    private static int currentLineIndex = 0;

    public static Label Text;
    public static Label Name;
    public static ColorRect textBox;
    public static void Show(string name, Action onComplete = null, params string[] text)
    {
        lines = text;
        currentLineIndex = 0;
        textBox.Visible = true;
        Mage.State = PlayerState.Interacting;
        Text.Text = lines[0];
        Name.Text = name;
        endCallback = onComplete;
    }

    private static Action endCallback;
    public static void Next()
    {
        if (lines == null || currentLineIndex >= lines.Length - 1)
        {
            textBox.Visible = false;
            Mage.State = PlayerState.Idle;
            endCallback?.Invoke();
        }
        else
        {
            currentLineIndex++;
            Text.Text = lines[currentLineIndex];
        }
    }
}
public partial class TextManager : CanvasGroup
{
    public override void _Ready()
    {
        Dialogue.Text = GetNode<Label>("DialogueBox/Text");
        Dialogue.Name = GetNode<Label>("DialogueBox/Name");
        Dialogue.textBox = GetNode<ColorRect>("DialogueBox");
        Dialogue.textBox.Visible = false;
    }
}
