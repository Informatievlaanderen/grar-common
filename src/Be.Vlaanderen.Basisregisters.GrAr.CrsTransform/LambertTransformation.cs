namespace Be.Vlaanderen.Basisregisters.GrAr.CrsTransform;

using System;
using System.Linq;
using Common.NetTopology;
using Gisvl.Gecko.CrsTransformer.NTS;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.Operation.Valid;
using GeometryFactory = NetTopologySuite.Geometries.GeometryFactory;

public static class LambertTransformation
{
    private static readonly LambertTransformer Lambert72To08Transformer = new(CoordinateSystem.Lambert72, CoordinateSystem.Lambert08);

    private static readonly OgcGeometryType[] SupportedGeometryTypes =
    [
        OgcGeometryType.Point,
        OgcGeometryType.MultiPoint,
        OgcGeometryType.LineString,
        OgcGeometryType.MultiLineString,
        OgcGeometryType.Polygon,
        OgcGeometryType.MultiPolygon
    ];

    public static T TransformFromLambert72To08<T>(this T geometry)
        where T : Geometry
    {
        return Lambert72To08Transformer.Transform(geometry, false);
    }

    public static T TransformFromLambert72To08<T>(this T geometry, int roundingPrecision)
        where T : Geometry
    {
        return Lambert72To08Transformer.Transform(geometry, false, roundingPrecision);
    }

    public static T TransformFromLambert08To72<T>(this T geometry)
        where T : Geometry
    {
        return Lambert72To08Transformer.Transform(geometry, true);
    }

    public static bool IsLambert72(this Geometry geometry)
    {
        return geometry.SRID == CoordinateSystem.Lambert72.GeometryFactory.SRID;
    }

    public static bool IsLambert08(this Geometry geometry)
    {
        return geometry.SRID == CoordinateSystem.Lambert08.GeometryFactory.SRID;
    }

    public static bool IsInsideFlandersUsingLambert72(this Geometry geometry)
    {
        return CoordinateSystem.Lambert72.Contains(geometry);
    }
    public static bool IsInsideFlandersUsingLambert08(this Geometry geometry)
    {
        return CoordinateSystem.Lambert08.Contains(geometry);
    }

    public static T RoundCoordinates<T>(this T geometry, int roundingPrecision)
        where T : Geometry
    {
        if (geometry is null)
            throw new ArgumentNullException(nameof(geometry));

        if (roundingPrecision < 0)
            throw new ArgumentOutOfRangeException(nameof(roundingPrecision), "Rounding precision must be non-negative.");

        var filter = new CoordinateRoundingFilter(roundingPrecision);
        geometry.Apply(filter);
        return geometry;
    }

    /// <summary>
    /// Brings the geometry to Lambert 72. A geometry that is not valid according to the default OGC rules
    /// (<see cref="Geometry.IsValid"/>) is returned unchanged; use
    /// <see cref="EnsureLambert72{T}(T, Func{Geometry, bool})"/> to validate with rules of your own.
    /// </summary>
    public static T EnsureLambert72<T>(this T geometry)
        where T : Geometry
        => geometry.EnsureLambert72(DefaultIsValid);

    /// <summary>
    /// Brings the geometry to Lambert 72, deciding validity with <paramref name="isValid"/>: a geometry it
    /// rejects is returned unchanged. Pass the rules the geometry was accepted with, e.g. an
    /// <see cref="IsValidOp"/> that allows a self-touching ring forming a hole, so a geometry valid by those
    /// rules but not by the default OGC ones is still transformed.
    /// </summary>
    public static T EnsureLambert72<T>(this T geometry, Func<Geometry, bool> isValid)
        where T : Geometry
    {
        return EnsureCoordinatesAreInCoordinateSystem(geometry, isValid, () =>
            geometry.IsInsideFlandersUsingLambert08()
                ? geometry.TransformFromLambert08To72()
                : geometry.WithSrid(CoordinateSystem.Lambert72.GeometryFactory.SRID));
    }

    /// <summary>
    /// Brings the geometry to Lambert 2008. A geometry that is not valid according to the default OGC rules
    /// (<see cref="Geometry.IsValid"/>) is returned unchanged; use
    /// <see cref="EnsureLambert08{T}(T, Func{Geometry, bool})"/> to validate with rules of your own.
    /// </summary>
    public static T EnsureLambert08<T>(this T geometry)
        where T : Geometry
        => geometry.EnsureLambert08(DefaultIsValid);

    /// <summary>
    /// Brings the geometry to Lambert 2008, deciding validity with <paramref name="isValid"/>: a geometry it
    /// rejects is returned unchanged.
    /// </summary>
    public static T EnsureLambert08<T>(this T geometry, Func<Geometry, bool> isValid)
        where T : Geometry
    {
        return EnsureCoordinatesAreInCoordinateSystem(geometry, isValid, () =>
            geometry.IsInsideFlandersUsingLambert72()
                ? geometry.TransformFromLambert72To08()
                : geometry.WithSrid(CoordinateSystem.Lambert08.GeometryFactory.SRID));
    }

    /// <summary>
    /// <see cref="EnsureLambert08{T}(T)"/>, rounding the result's coordinates to
    /// <paramref name="roundingPrecision"/> decimals.
    /// </summary>
    public static T EnsureLambert08<T>(this T geometry, int roundingPrecision)
        where T : Geometry
        => geometry.EnsureLambert08(roundingPrecision, DefaultIsValid);

    /// <summary>
    /// <see cref="EnsureLambert08{T}(T, Func{Geometry, bool})"/>, rounding the result's coordinates to
    /// <paramref name="roundingPrecision"/> decimals.
    /// </summary>
    public static T EnsureLambert08<T>(this T geometry, int roundingPrecision, Func<Geometry, bool> isValid)
        where T : Geometry
    {
        return EnsureCoordinatesAreInCoordinateSystem(geometry, isValid, () =>
            geometry.IsInsideFlandersUsingLambert72()
                ? geometry.TransformFromLambert72To08(roundingPrecision)
                : geometry.WithSrid(CoordinateSystem.Lambert08.GeometryFactory.SRID).RoundCoordinates(roundingPrecision));
    }

    private static bool DefaultIsValid(Geometry geometry) => geometry.IsValid;

    private static T EnsureCoordinatesAreInCoordinateSystem<T>(T geometry, Func<Geometry, bool> isValid, Func<T> transformValidGeometry)
        where T : Geometry
    {
        if (geometry is null)
            throw new ArgumentNullException(nameof(geometry));

        if (isValid is null)
            throw new ArgumentNullException(nameof(isValid));

        if (!SupportedGeometryTypes.Contains(geometry.OgcGeometryType) || !isValid(geometry))
        {
            return geometry;
        }

        return transformValidGeometry();
    }

    private sealed class FlandersCoordinateSystem
    {
        public GeometryFactory GeometryFactory { get; }

        private readonly Polygon _boundingBox;

        public FlandersCoordinateSystem(GeometryFactory geometryFactory, string boundingBoxWkt)
        {
            if (geometryFactory.SRID <= 0)
            {
                throw new ArgumentException("SRID must be greater than 0.", nameof(geometryFactory));
            }

            GeometryFactory = geometryFactory;
            _boundingBox = (Polygon)new WKTReader().Read(boundingBoxWkt);
            _boundingBox.SRID = GeometryFactory.SRID;
        }

        public bool Contains(Geometry geometry)
        {
            return geometry.Envelope.Intersects(_boundingBox);
        }
    }

    private static class CoordinateSystem
    {
        public static readonly FlandersCoordinateSystem Lambert72 = new(
            NtsGeometryFactory.CreateGeometryFactoryLambert72(),
            "POLYGON ((21492.616926517032 152558.5059805829, 21492.616926874573 244521.11300331634, 259366.13819444185 244521.11300324462, 259366.13819474622 152558.50598051306, 21492.616926517032 152558.5059805829))"
        );
        public static readonly FlandersCoordinateSystem Lambert08 = new(
            NtsGeometryFactory.CreateGeometryFactoryLambert2008(),
            "POLYGON ((521398.8154037502 652516.2224709671, 521398.8154037502 744502.4871143429, 759275.2584176834 744502.4871143429, 759275.2584176834 652516.2224709671, 521398.8154037502 652516.2224709671))"
        );
    }

    private sealed class LambertTransformer
    {
        private readonly FlandersCoordinateSystem _source;
        private readonly FlandersCoordinateSystem _target;
        private readonly FeatureTransformer _transformer;

        public LambertTransformer(FlandersCoordinateSystem source, FlandersCoordinateSystem target)
        {
            _source = source;
            _target = target;
            _transformer = new FeatureTransformer(source.GeometryFactory.SRID, target.GeometryFactory.SRID);
        }

        public T Transform<T>(T geometry, bool inverse) where T : Geometry
        {
            var sourceSrid = inverse ? _target.GeometryFactory.SRID : _source.GeometryFactory.SRID;
            if (geometry.SRID != -1 && geometry.SRID != sourceSrid)
            {
                throw new ArgumentException($"Invalid SRID. Expected {sourceSrid}.", nameof(geometry));
            }

            var targetCoordinateSystem = inverse ? _source : _target;
            var feature = new Feature(geometry, new AttributesTable());
            var transformedGeometry = inverse
                ? _transformer.InverseTransform(feature, targetCoordinateSystem.GeometryFactory).Geometry
                : _transformer.Transform(feature, targetCoordinateSystem.GeometryFactory).Geometry;

            transformedGeometry.SRID = targetCoordinateSystem.GeometryFactory.SRID;

            return (T)transformedGeometry;
        }

        public T Transform<T>(T geometry, bool inverse, int roundingPrecision) where T : Geometry
        {
            var transformedGeometry = Transform(geometry, inverse);

            if (roundingPrecision < 0)
                throw new ArgumentOutOfRangeException(nameof(roundingPrecision), "Rounding precision must be non-negative.");

            return transformedGeometry.RoundCoordinates(roundingPrecision);
        }
    }

    public sealed class CoordinateRoundingFilter : ICoordinateSequenceFilter
    {
        private readonly int _roundingPrecision;

        public CoordinateRoundingFilter(int roundingPrecision)
        {
            _roundingPrecision = roundingPrecision;
        }

        public bool Done => false;

        public bool GeometryChanged => true;

        public void Filter(CoordinateSequence seq, int i)
        {
            seq.SetOrdinate(i, Ordinate.X, Math.Round(seq.GetX(i), _roundingPrecision, MidpointRounding.AwayFromZero));
            seq.SetOrdinate(i, Ordinate.Y, Math.Round(seq.GetY(i), _roundingPrecision, MidpointRounding.AwayFromZero));
        }
    }
}

