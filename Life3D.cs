namespace Life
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

        // Get index for the flat array
        public int Index(int x, int y, int z)
        {
            return x + y * Width + z * Width * Height;
        }

        // Get bool at index
        public bool Get(int x, int y, int z)
        {
            return G[Index(x, y, z)];
        }

        // Set bool at index
        public void Set(int x, int y, int z, bool value)
        {
            G[Index(x, y, z)] = value;
        }

        // Returns the live neighbors around this cell
        public int CountNeighbors(int x, int y, int z)
        {
            // Counter for live neighbours (true bools around it)
            int count = 0;
            // Loop from -1 to 1 inclusive for all x,y,z
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        if (dx == 0 && dy == 0 && dz == 0) // skip cell itself
                            continue;
                        // Temp vars for neighbours
                        int nx = x + dx;
                        int ny = y + dy;
                        int nz = z + dz;
                        // Check bounds
                        if (
                            nx < 0
                            || nx >= Width
                            || ny < 0
                            || ny >= Height
                            || nz < 0
                            || nz >= Depth
                        )
                        {
                            continue;
                        }
                        // Finally check cell, if alive (true) add to count
                        if (Get(nx, ny, nz))
                            count++;
                    }
                }
            }
            return count;
        }

        // Iterations, follows B4/S45 for now
        public void Step()
        {
            // Buffer for output so no reading dirty data
            bool[] next = new bool[G.Length];
            // Go through each cell in the grid
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    for (int z = 0; z < Depth; z++)
                    {
                        // Must check all cells for neighbours to apply logic
                        int neighbours = CountNeighbors(x, y, z);
                        bool alive = Get(x, y, z);
                        // Temp var for output buffer
                        bool nextState;
                        // If it has 4 or 5 neighbours and alive, stays alive, otherwise dies
                        if (alive)
                            nextState = (neighbours == 4 || neighbours == 5);
                        // If it has 4 neighbours and dead, turns alive, otherwise stays dead
                        else
                            nextState = (neighbours == 4);

                        next[Index(x, y, z)] = nextState;
                    }
                }
            }
            // Overwrite the grid with the buffer
            G = next;
        }
    }
}
