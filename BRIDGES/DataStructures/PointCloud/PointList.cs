using MathNet.Numerics.LinearAlgebra;
using System;
using System.Collections.Generic;
using System.Text;
using Alg_Set = BRIDGES.Algebra.Sets;
using MathNet.Numerics.LinearAlgebra;

namespace BRIDGES.DataStructures.PointCloud
{
    class PointList<TPoint> : PointCloud<TPoint>
    where TPoint : Alg_Set.Additive.IAbelianGroup<TPoint>, Alg_Set.IGroupAction<double, TPoint>
    {
        #region Fields
        protected List<TPoint> _vertices;
        #endregion

        #region Properties
        /// <summary>
        /// Gets the vertices of the point cloud
        /// </summary>
        public List<TPoint> Vertices { get { return _vertices; } }
        /// <summary>
        /// Gets the vertex count
        /// </summary>
        public override int VertexCount  { get { return _vertices.Count;} }
        #endregion

        #region Methods
        public override TPoint BaryCentre()
        {
            throw new NotImplementedException();
        }

        public override Matrix<double> ComputeCovarianceMatrix()
        {
            throw new NotImplementedException();
        }

        public override void MoveToOrigin()
        {
            throw new NotImplementedException();
        }

        public override void Scale(double ratio)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
