namespace Life3D
{
    public class Life3D
    {
        // Field(s)
        public bool[] G; // x + y * width + z * width * height indexing (flat array)
        public int Width;
        public int Height;
        public int Depth;

        // Constructor
        public Life3D(int width, int height, int depth)
        {
            Width = width;
            Height = height;
            Depth = depth;
            G = new bool[width * height * depth];
        }
        // Functions
    }
}
