using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Tests.EditMode.Combat
{
    public sealed class OrientedBoxTests
    {
        // A snow wall: 3 m wide, 1.5 m tall, 0.8 m thick, standing on the origin.
        private static OrientedBox Wall(Vector3 center, float yaw)
        {
            return new OrientedBox(center + (Vector3.up * 0.75f), new Vector3(1.5f, 0.75f, 0.4f), yaw);
        }

        [Test]
        public void ContainsPointsInsideAndRejectsPointsOutside()
        {
            OrientedBox box = Wall(Vector3.zero, 0f);

            Assert.That(box.Contains(new Vector3(1.4f, 1f, 0.3f)), Is.True);
            Assert.That(box.Contains(new Vector3(1.6f, 1f, 0f)), Is.False);
            Assert.That(box.Contains(new Vector3(0f, 1.6f, 0f)), Is.False);
            Assert.That(box.Contains(new Vector3(0f, 1f, 0.5f)), Is.False);
        }

        [Test]
        public void RotationIsHonoured()
        {
            // Turned 90 degrees, the 3 m span runs along Z instead of X.
            OrientedBox box = Wall(Vector3.zero, 90f);

            Assert.That(box.Contains(new Vector3(0f, 1f, 1.4f)), Is.True);
            Assert.That(box.Contains(new Vector3(1.4f, 1f, 0f)), Is.False);
        }

        [Test]
        public void Corners_AreReturnedInWorldSpace()
        {
            Vector2[] corners = Wall(new Vector3(10f, 0f, 5f), 0f).FootprintCorners();

            Assert.That(corners, Has.Length.EqualTo(4));
            Assert.That(corners, Has.Some.EqualTo(new Vector2(11.5f, 5.4f)));
            Assert.That(corners, Has.Some.EqualTo(new Vector2(8.5f, 4.6f)));
        }

        [Test]
        public void SeparatedBoxesDoNotIntersect()
        {
            Assert.That(Wall(Vector3.zero, 0f).Intersects(Wall(new Vector3(0f, 0f, 1f), 0f)), Is.False);
        }

        [Test]
        public void OverlappingBoxesIntersect()
        {
            Assert.That(Wall(Vector3.zero, 0f).Intersects(Wall(new Vector3(2f, 0f, 0.3f), 0f)), Is.True);
        }

        [Test]
        public void RotatedBoxesAreTestedOnEveryAxis()
        {
            // Two parallel walls turned 45 degrees, 1 m apart across their thickness (0.8 m combined).
            // Their axis-aligned bounds overlap heavily; the rotated shapes do not touch.
            OrientedBox a = Wall(Vector3.zero, 45f);
            OrientedBox b = Wall(new Vector3(0.71f, 0f, 0.71f), 45f);

            Assert.That(a.Intersects(b), Is.False);
        }

        [Test]
        public void CrossedBoxesIntersect()
        {
            Assert.That(Wall(Vector3.zero, 0f).Intersects(Wall(Vector3.zero, 90f)), Is.True);
        }

        [Test]
        public void BoxesAtDifferentHeightsDoNotIntersect()
        {
            Assert.That(Wall(Vector3.zero, 0f).Intersects(Wall(new Vector3(0f, 2f, 0f), 0f)), Is.False);
        }

        [Test]
        public void UprightCylinder_OverlapsWhenItTouchesTheFootprint()
        {
            OrientedBox box = Wall(Vector3.zero, 0f);

            // A player capsule (radius 0.35 m, 1.8 m tall) standing just in front of the wall.
            Assert.That(box.IntersectsCylinder(new Vector3(0f, 0f, 0.7f), 0.35f, 1.8f), Is.True);
            Assert.That(box.IntersectsCylinder(new Vector3(0f, 0f, 0.8f), 0.35f, 1.8f), Is.False);
        }

        [Test]
        public void UprightCylinder_NearACornerUsesTrueDistance()
        {
            OrientedBox box = Wall(Vector3.zero, 0f);

            // Diagonally off the corner (1.5, 0.4): within the AABB-expanded square but 0.42 m away.
            Assert.That(box.IntersectsCylinder(new Vector3(1.8f, 0f, 0.7f), 0.35f, 1.8f), Is.False);
        }

        [Test]
        public void UprightCylinder_AboveTheBoxDoesNotOverlap()
        {
            Assert.That(Wall(Vector3.zero, 0f).IntersectsCylinder(new Vector3(0f, 2f, 0f), 0.35f, 1.8f), Is.False);
        }
    }
}
