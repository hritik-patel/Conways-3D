using System;
using Vector3 = System.Numerics.Vector3; // Alias vector3 as System.Numerics contains a 4x4 matrix implementation
using Vector4 = System.Numerics.Vector4;

namespace Matrix
{
    public struct Matrix4x4
    {
        // Field(s)
        public float[] M;

        // Constructor
        public Matrix4x4()
        {
            // Create the field, all 0s
            M = new float[16];
        }

        // Returns a 4x4 idenity matrix: 1000, 0100, 0010, 0001
        public static Matrix4x4 Identity()
        {
            var result = new Matrix4x4();
            result.M[0] = 1f;
            result.M[5] = 1f;
            result.M[10] = 1f;
            result.M[15] = 1f;
            return result;
        }

        // Returns a translation matrix by x y z
        public static Matrix4x4 Translation(float x, float y, float z)
        {
            var result = Identity();
            result.M[3] = x;
            result.M[7] = y;
            result.M[11] = z;
            return result;
        }

        // Returns a scale matrix with factors x y z
        public static Matrix4x4 Scale(float x, float y, float z)
        {
            var result = new Matrix4x4();
            result.M[0] = x;
            result.M[5] = y;
            result.M[10] = z;
            result.M[15] = 1f;
            return result;
        }

        // Returns a rotation matrix rotated about the x axis
        public static Matrix4x4 RotationX(float angleRadians)
        {
            var result = Identity();
            float c = MathF.Cos(angleRadians);
            float s = MathF.Sin(angleRadians);
            result.M[5] = c;
            result.M[6] = -s;
            result.M[9] = s;
            result.M[10] = c;
            return result;
        }

        // Returns a rotation matrix rotated about the y axis
        public static Matrix4x4 RotationY(float angleRadians)
        {
            var result = Identity();
            float c = MathF.Cos(angleRadians);
            float s = MathF.Sin(angleRadians);
            // Flipped pattern to maintain a consistant rotation direction
            result.M[0] = c;
            result.M[2] = s;
            result.M[8] = -s;
            result.M[10] = c;
            return result;
        }

        // Returns a rotation matrix rotated about the z axis
        public static Matrix4x4 RotationZ(float angleRadians)
        {
            var result = Identity();
            float c = MathF.Cos(angleRadians);
            float s = MathF.Sin(angleRadians);
            result.M[0] = c;
            result.M[1] = -s;
            result.M[4] = s;
            result.M[5] = c;
            return result;
        }

        // Perspective matrix, the final matrix applied to get 2D points
        public static Matrix4x4 Perspective(
            // Camera view cone width
            float fovRadians,
            // Width / Height of render window
            float aspectRatio,
            // Anything less than this depth gets clipped
            float near,
            // Anything larger than this depth gets clipped
            float far
        )
        {
            // Start with a 0 matrix
            var result = new Matrix4x4();
            float tanHalfFov = MathF.Tan(fovRadians / 2f);
            result.M[0] = 1f / (aspectRatio * tanHalfFov);
            result.M[5] = 1f / tanHalfFov;
            result.M[10] = -(far + near) / (far - near);
            result.M[11] = -(2f * far * near) / (far - near);
            result.M[14] = -1f;
            result.M[15] = 0f;

            return result;
        }

        // Matrix multiplcation
        public static Matrix4x4 Multiply(Matrix4x4 a, Matrix4x4 b)
        {
            var result = new Matrix4x4();
            // Temp value for result matrix index
            int p = 0;
            // Go through each row
            for (int i = 0; i < 4; i++)
            {
                // Go through each column
                for (int j = 0; j < 4; j++)
                {
                    // Temp value to hold the sum of the products
                    float sum = 0f;
                    for (int k = 0; k < 4; k++)
                    {
                        sum += a.M[i * 4 + k] * b.M[j + k * 4];
                    }
                    // Store result
                    result.M[p] = sum;
                    // Increment index
                    p++;
                }
            }
            return result;
        }

        // Operator overload for better readability in later code
        public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)
        {
            return Multiply(a, b);
        }

        // Transforms a point by the transformations the matrix represents
        public Vector3 TransformPoint(Vector3 point)
        {
            float x = point.X;
            float y = point.Y;
            float z = point.Z;
            float w = 1f;

            float resultX = M[0] * x + M[1] * y + M[2] * z + M[3] * w;
            float resultY = M[4] * x + M[5] * y + M[6] * z + M[7] * w;
            float resultZ = M[8] * x + M[9] * y + M[10] * z + M[11] * w;

            return new Vector3(resultX, resultY, resultZ);
        }

        // Converter from my Matrix4x4 into a XNA matrix
        public Microsoft.Xna.Framework.Matrix ToXna(Matrix4x4 x)
        {
            return new Microsoft.Xna.Framework.Matrix(
                x.M[0],
                x.M[1],
                x.M[2],
                x.M[3],
                x.M[4],
                x.M[5],
                x.M[6],
                x.M[7],
                x.M[8],
                x.M[9],
                x.M[10],
                x.M[11],
                x.M[12],
                x.M[13],
                x.M[14],
                x.M[15]
            );
        }
    }
}
