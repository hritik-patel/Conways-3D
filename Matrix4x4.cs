using System;

namespace Matrix
{
    public struct Matrix4x4
    {
        // Fields
        public float[] M;

        // Constructor
        public Matrix4x4()
        {
            // Create the field, all 0s
            M = new float[16];
        }

        // Idenity matrix: 1000, 0100, 0010, 0001
        public static Matrix4x4 Identity()
        {
            var result = new Matrix4x4();
            result.M[0] = 1f;
            result.M[5] = 1f;
            result.M[10] = 1f;
            result.M[15] = 1f;
            return result;
        }

        public static Matrix4x4 Translation(float x, float y, float z)
        {
            throw new NotImplementedException();
        }

        public static Matrix4x4 Scale(float x, float y, float z)
        {
            throw new NotImplementedException();
        }

        public static Matrix4x4 RotationX(float angleRadians)
        {
            throw new NotImplementedException();
        }

        public static Matrix4x4 RotationY(float angleRadians)
        {
            throw new NotImplementedException();
        }

        public static Matrix4x4 RotationZ(float angleRadians)
        {
            throw new NotImplementedException();
        }
    }
}
