// 231 Calendar — window recovery, AGPL-3.0-or-later
using System.Drawing;
namespace Calendar231;
internal static class WindowGeometry
{
    // Require the title strip and a useful part of the window on one working area.
    public static bool IsUsable(Rectangle bounds, IEnumerable<Rectangle> areas)
    {
        if (bounds.Width < 160 || bounds.Height < 120 || bounds.Width > 32768 || bounds.Height > 32768 ||
            Math.Abs((long)bounds.X) > 1000000 || Math.Abs((long)bounds.Y) > 1000000)
            return false;
        return areas.Any(area =>
        {
            var visible = Rectangle.Intersect(bounds, area);
            var title = Rectangle.Intersect(new Rectangle(bounds.X, bounds.Y, bounds.Width, 40), area);
            return visible.Width >= Math.Min(160, area.Width) &&
                   visible.Height >= Math.Min(120, area.Height) &&
                   title.Width >= Math.Min(160, area.Width) &&
                   title.Height >= Math.Min(24, area.Height) &&
                   bounds.Width <= area.Width && bounds.Height <= area.Height;
        });
    }

    public static Rectangle Default(Rectangle area, int gap, int preferredWidth)
    {
        gap = Math.Clamp(gap, 0, Math.Max(0, Math.Min(area.Width, area.Height) / 8));
        int w = Math.Max(1, Math.Min(Math.Max(320, Math.Min(preferredWidth, area.Width / 2)), area.Width - 2 * gap));
        int h = Math.Max(1, area.Height - 2 * gap);
        return new Rectangle(area.Right - w - gap, area.Top + gap, w, h);
    }
}
