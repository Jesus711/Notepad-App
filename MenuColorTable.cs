using System.Drawing;
using System.Windows.Forms;

public sealed class MenuColorTable : ProfessionalColorTable
{
    private bool _isDark;
    private int darkness = 90;
    private int brightness = 230;
    public MenuColorTable(bool isDark) => _isDark = isDark;
    public override Color MenuItemSelected => _isDark ? Color.FromArgb(darkness, darkness, darkness) : Color.FromArgb(brightness,brightness,brightness);

    public override Color MenuItemSelectedGradientBegin
    {
        get { return MenuItemSelected; }
    }
    public override Color MenuItemSelectedGradientEnd
    {
        get { return MenuItemSelected; }
    }

    public override Color MenuItemBorder
    {
        get { return Color.Black; }
    }

    // Background color of drop-down menu container
    public override Color ToolStripDropDownBackground => _isDark ? Color.FromArgb(darkness,darkness,darkness) : Color.FromArgb(brightness,brightness,brightness);

    public override Color MenuBorder => _isDark ? Color.White : Color.Black;

    //The vertical side margin for Checks/Image Margin
    public override Color ImageMarginGradientBegin => _isDark ? Color.FromArgb(darkness, darkness, darkness) : Color.LightGray;
    public override Color ImageMarginGradientMiddle => _isDark ? Color.FromArgb(darkness, darkness, darkness) : Color.LightGray;
    public override Color ImageMarginGradientEnd => _isDark ? Color.FromArgb(darkness, darkness, darkness) : Color.LightGray;

    public override Color MenuItemPressedGradientBegin => _isDark ? Color.FromArgb(darkness, darkness, darkness) : Color.FromArgb(brightness,brightness,brightness);
    public override Color MenuItemPressedGradientEnd => _isDark ? Color.FromArgb(darkness, darkness, darkness) : Color.FromArgb(brightness,brightness,brightness);
}
