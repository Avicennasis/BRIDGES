using System;
using System.Collections.Generic;
using System.Text;
using BRIDGES.Geometry.Euclidean3D;

namespace BRIDGES.Geometry.Processing.Primitives
{
    /// <summary>
    /// Class for a cylinder
    /// </summary>
    public class Cylinder
    {
        #region Fields
        /// <summary>
        /// The parameters describing the parameters
        /// </summary>
        protected double[] _parameters;
        /// <summary>
        /// States whether the cylinder is valid or not
        /// </summary>
        protected bool _isValid;
        #endregion

        #region Properties
        /// <summary>
        /// Eulerian angle for the orientation of cylinder axis
        /// </summary>
        protected double Theta { get { return _parameters[0]; } }
        /// <summary>
        /// Eulerian angle for orientation of cylinder axis
        /// </summary>
        protected double Phi { get { return _parameters[1]; } }
        /// <summary>
        /// Describes the position of the center
        /// </summary>
        protected double Alpha{ get { return _parameters[2]; }}
        /// <summary>
        /// Describes the position of the center
        /// </summary>
        protected double Beta { get { return _parameters[3]; } }
        /// <summary>
        /// Gets the radius of the cylinder
        /// </summary>
        public double Radius { get { return _parameters[4]; } }
        /// <summary>
        /// Gets a point on the axis of the cylinder
        /// </summary>
        public Point Center { get 
            {
                double xC = Alpha * Math.Cos(Theta) * Math.Cos(Phi) - Beta * Math.Sin(Phi);
                double yC = Alpha * Math.Cos(Theta) * Math.Sin(Phi) + Beta * Math.Cos(Phi);
                double zC = -Alpha * Math.Sin(Theta);
                return new Euclidean3D.Point(xC, yC, zC);
            } 
        }
        /// <summary>
        /// Gets the tangent vector of the cylinder axis
        /// </summary>
        public Vector AxisVector { get
            {
                double xA = Math.Cos(Phi) * Math.Sin(Theta);
                double yA = Math.Sin(Theta) * Math.Sin(Phi);
                double zA = Math.Cos(Theta);
                return new Euclidean3D.Vector(xA, yA, zA);
            }
        }
        /// <summary>
        /// Gets the axis of the cyldinder
        /// </summary>
        public Line Line { get {
                Euclidean3D.Line line = new Euclidean3D.Line(Center, AxisVector); 
                return line;  } }
        #endregion

        #region Constructors
        /// <summary>
        /// Initialize a new instance of Cylinder from an axis and radius
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="radius"></param>
        public Cylinder(Line axis, double radius)
        {
            _parameters = new double[5];
            Vector tangent = axis.Axis;
            Vector center = new Vector(axis.Origin);
            tangent.Unitise();
            _parameters[0] = Math.Acos(tangent.Z);
            _parameters[1] = Math.Asin(tangent.X) / _parameters[0];
            //Construction du centre
            double ct = Math.Cos(_parameters[0]);
            double cp = Math.Cos(_parameters[1]);
            double st = Math.Sin(_parameters[0]);
            double sp = Math.Sin(_parameters[1]);
            Vector u1 = new Vector(ct * cp, ct * sp, st);
            Vector u2 = new Vector(-sp, cp, 0);
            _parameters[2] = Vector.DotProduct(u1, center);
            _parameters[3] = Vector.DotProduct(u2, center);
            _parameters[4] = radius;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Updates the coordinates of a cylinder
        /// </summary>
        /// <param name="theta"></param>
        /// <param name="phi"></param>
        /// <param name="alpha"></param>
        /// <param name="beta"></param>
        /// <param name="radius"></param>
        public void UpdateCylinder(double theta, double phi, double alpha,double beta, double radius) { }
        #endregion
    }
}
