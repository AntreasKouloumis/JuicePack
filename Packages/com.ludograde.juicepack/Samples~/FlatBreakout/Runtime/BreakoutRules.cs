using System;

namespace LudoGrade.JuicePack.Lab
{
    /// <summary>The breakout maths with no engine types: ball against box, and the paddle's bounce angle.</summary>
    public static class BreakoutRules
    {
        /// <summary>
        /// Circle against an axis-aligned box. On a hit, returns the surface normal (nx, ny) and how far to push the ball
        /// out along it.
        /// </summary>
        public static bool CircleVsBox(float cx, float cy, float radius, float bx, float by, float halfWidth, float halfHeight,
            out float nx, out float ny, out float push)
        {
            float closestX = Math.Max(bx - halfWidth, Math.Min(cx, bx + halfWidth));
            float closestY = Math.Max(by - halfHeight, Math.Min(cy, by + halfHeight));
            float dx = cx - closestX;
            float dy = cy - closestY;
            float distanceSquared = dx * dx + dy * dy;

            nx = 0f;
            ny = 0f;
            push = 0f;
            if (distanceSquared > radius * radius)
                return false;

            if (distanceSquared > 1e-8f)
            {
                float distance = (float)Math.Sqrt(distanceSquared);
                nx = dx / distance;
                ny = dy / distance;
                push = radius - distance;
                return true;
            }

            // Centre inside the box: leave by the nearest face.
            float left = cx - (bx - halfWidth);
            float right = bx + halfWidth - cx;
            float bottom = cy - (by - halfHeight);
            float top = by + halfHeight - cy;
            float smallest = Math.Min(Math.Min(left, right), Math.Min(bottom, top));

            if (smallest == left) { nx = -1f; push = left + radius; }
            else if (smallest == right) { nx = 1f; push = right + radius; }
            else if (smallest == bottom) { ny = -1f; push = bottom + radius; }
            else { ny = 1f; push = top + radius; }

            return true;
        }

        /// <summary>
        /// Direction off the paddle from where the ball hit it: -1 is the left edge, 1 the right edge. The angle from
        /// straight up grows linearly to maxAngleDegrees at the edges.
        /// </summary>
        public static void PaddleBounce(float offset, float maxAngleDegrees, out float dx, out float dy)
        {
            float clamped = Math.Max(-1f, Math.Min(1f, offset));
            double angle = clamped * maxAngleDegrees * Math.PI / 180.0;
            dx = (float)Math.Sin(angle);
            dy = (float)Math.Cos(angle);
        }

        /// <summary>Reflects a velocity off a surface with this normal, only if it is moving into the surface.</summary>
        public static void Reflect(ref float vx, ref float vy, float nx, float ny)
        {
            float dot = vx * nx + vy * ny;
            if (dot >= 0f)
                return;

            vx -= 2f * dot * nx;
            vy -= 2f * dot * ny;
        }
    }
}
