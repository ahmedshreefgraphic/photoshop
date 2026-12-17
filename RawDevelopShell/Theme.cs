using System.Drawing;
using System.Windows.Forms;

namespace RawDevelopShell
{
    internal static class Theme
    {
        public static readonly Color Window = Color.FromArgb(30, 30, 30);
        public static readonly Color Panel = Color.FromArgb(43, 43, 43);
        public static readonly Color MenuBar = Color.FromArgb(51, 51, 51);
        public static readonly Color Border = Color.FromArgb(70, 70, 70);
        public static readonly Color Text = Color.FromArgb(224, 224, 224);
        public static readonly Color TextDim = Color.FromArgb(150, 150, 150);
        public static readonly Color Canvas = Color.FromArgb(24, 24, 24);
        public static readonly Color Hover = Color.FromArgb(64, 64, 64);
    }

    internal sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected { get { return Theme.Hover; } }
        public override Color MenuItemSelectedGradientBegin { get { return Theme.Hover; } }
        public override Color MenuItemSelectedGradientEnd { get { return Theme.Hover; } }
        public override Color MenuItemPressedGradientBegin { get { return Theme.Hover; } }
        public override Color MenuItemPressedGradientEnd { get { return Theme.Hover; } }
        public override Color MenuItemBorder { get { return Theme.Border; } }
        public override Color MenuBorder { get { return Theme.Border; } }
        public override Color ToolStripDropDownBackground { get { return Theme.Panel; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Panel; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Panel; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Panel; } }
        public override Color MenuStripGradientBegin { get { return Theme.MenuBar; } }
        public override Color MenuStripGradientEnd { get { return Theme.MenuBar; } }
        public override Color ToolStripGradientBegin { get { return Theme.MenuBar; } }
        public override Color ToolStripGradientMiddle { get { return Theme.MenuBar; } }
        public override Color ToolStripGradientEnd { get { return Theme.MenuBar; } }
        public override Color StatusStripGradientBegin { get { return Theme.MenuBar; } }
        public override Color StatusStripGradientEnd { get { return Theme.MenuBar; } }
        public override Color SeparatorDark { get { return Theme.Border; } }
        public override Color SeparatorLight { get { return Theme.Border; } }
        public override Color CheckBackground { get { return Theme.Hover; } }
        public override Color CheckSelectedBackground { get { return Theme.Hover; } }
    }

    internal sealed class DarkRenderer : ToolStripProfessionalRenderer
    {
        public DarkRenderer() : base(new DarkColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.Text : Theme.TextDim;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Theme.Text;
            base.OnRenderArrow(e);
        }
    }
}
