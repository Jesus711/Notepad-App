public class DarkModeRenderer : ToolStripProfessionalRenderer
{
    private Color _textColor;

    public DarkModeRenderer(ProfessionalColorTable colorTable, Color textColor)
        : base(colorTable)
    {
        _textColor = textColor;
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = _textColor;
        base.OnRenderItemText(e);
    }
}
