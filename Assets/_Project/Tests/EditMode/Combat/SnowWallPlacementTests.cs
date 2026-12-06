using System.Collections.Generic;
using NUnit.Framework;
using SnowballBattleRoyale.Domain;
using UnityEngine;

namespace SnowballBattleRoyale.Tests.EditMode.Combat
{
    public sealed class SnowWallPlacementTests
    {
        private SnowWallPlacement _placement;

        [SetUp]
        public void SetUp()
        {
            _placement = new SnowWallPlacement(size: new Vector3(3f, 1.5f, 0.8f), distance: 2.2f);
        }

        [Test]
        public void WallStandsInFrontOfTheBuilderFacingTheSameWay()
        {
            OrientedBox box = _placement.BoxFor(new Vector3(10f, 0f, 10f), yawDegrees: 90f, groundHeight: 3f);

            Assert.That(box.Center.x, Is.EqualTo(12.2f).Within(1e-4f));
            Assert.That(box.Center.z, Is.EqualTo(10f).Within(1e-4f));
            Assert.That(box.YawDegrees, Is.EqualTo(90f));
            Assert.That(box.Center.y, Is.EqualTo(3f + 0.75f).Within(1e-4f));
        }

        [Test]
        public void WallHasTheSpecifiedSize()
        {
            OrientedBox box = _placement.BoxFor(Vector3.zero, 0f, 0f);

            Assert.That(box.HalfExtents, Is.EqualTo(new Vector3(1.5f, 0.75f, 0.4f)));
        }

        [Test]
        public void CannotPlaceOverAnotherWall()
        {
            OrientedBox existing = _placement.BoxFor(Vector3.zero, 0f, 0f);
            OrientedBox candidate = _placement.BoxFor(new Vector3(1f, 0f, 0f), 0f, 0f);

            Assert.That(
                _placement.IsClear(candidate, new List<OrientedBox> { existing }, new List<(Vector3, float, float)>()),
                Is.False);
        }

        [Test]
        public void CannotPlaceOntoSomeone()
        {
            OrientedBox candidate = _placement.BoxFor(Vector3.zero, 0f, 0f);
            var someone = new List<(Vector3 Feet, float Radius, float Height)> { (new Vector3(0f, 0f, 2.2f), 0.35f, 1.8f) };

            Assert.That(_placement.IsClear(candidate, new List<OrientedBox>(), someone), Is.False);
        }

        [Test]
        public void PlacingInTheOpenIsFine()
        {
            OrientedBox candidate = _placement.BoxFor(Vector3.zero, 0f, 0f);
            var builder = new List<(Vector3 Feet, float Radius, float Height)> { (Vector3.zero, 0.35f, 1.8f) };

            Assert.That(_placement.IsClear(candidate, new List<OrientedBox>(), builder), Is.True);
        }
    }
}
