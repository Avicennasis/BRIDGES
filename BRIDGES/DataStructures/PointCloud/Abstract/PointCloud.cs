using System;
using System.Collections.Generic;
using System.Text;

using Alg_Set = BRIDGES.Algebra.Sets;
using MathNet.Numerics.LinearAlgebra;

namespace BRIDGES.DataStructures.PointCloud
{
    /// <summary>
    /// Abstract class for a point cloud data structure.
    /// </summary>
    /// <typeparam name="TPoint">Type for the position of the vertices</typeparam>
    public abstract class PointCloud<TPoint>
    where TPoint:Alg_Set.Additive.IAbelianGroup<TPoint>, Alg_Set.IGroupAction<double, TPoint>
    {
        #region Abstract Properties
        /// <summary>
        /// Gets the number of vertices in the point cloud.
        /// </summary>
        public abstract int VertexCount { get; }
        #endregion
        #region Constructors

        #endregion

        #region Abstract Methods
        /// <summary>
        /// Computes the barycentre of a point cloud
        /// </summary>
        /// <returns></returns>
        public abstract TPoint BaryCentre();
        /// <summary>
        /// Moves the point cloud so that it's barycentre is located at the origin
        /// </summary>
        public abstract void MoveToOrigin();
        /// <summary>
        /// Scales each coordinates by a constant ratio.
        /// </summary>
        /// <param name="ratio">The scaling factor</param>
        public abstract void Scale(double ratio);
        /// <summary>
        /// Computes the covariance matrix of the point cloud
        /// </summary>
        /// <returns></returns>
        public abstract Matrix<double> ComputeCovarianceMatrix();
        #endregion
    }
}
