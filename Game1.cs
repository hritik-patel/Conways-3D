using Life;
using Matrix;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Conway3D;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics; // graphic settings (window size, fullscreen etc)
    private VertexBuffer _vertexBuffer; // buffer for vertices in GPU memory
    private IndexBuffer _indexBuffer; // buffer for indices in GPU memory
    private BasicEffect _bEffect; // simple shader for coloured vertices (supports optional texturing, vertex coloring, fog, and lighting)
    private int _triangleCount; // number of triangles to render
    private Life3D _life;
    private float _stepTimer = 0f; // step timer
    private const float StepInterval = 1f; // time between running Step() iterations

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // Init the grid
        _life = new Life3D(10, 10, 10);
        // Seed (can make random later)
        _life.Set(5, 5, 5, true);
        _life.Set(5, 5, 4, true);
        _life.Set(5, 5, 6, true);
        _life.Set(5, 4, 5, true);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        // Define the 8 corners of a unit cube + a colour, centered at origin
        VertexPositionColor[] verts = new VertexPositionColor[]
        {
            new(new Vector3(0f, 0f, 0f), Color.Black),
            new(new Vector3(1f, 0f, 0f), Color.Red),
            new(new Vector3(1f, 1f, 0f), Color.Yellow),
            new(new Vector3(0f, 1f, 0f), Color.Green),
            new(new Vector3(0f, 0f, 1f), Color.Blue),
            new(new Vector3(1f, 0f, 1f), Color.Magenta),
            new(new Vector3(1f, 1f, 1f), Color.White),
            new(new Vector3(0f, 1f, 1f), Color.Cyan),
        };

        // Create triangles from the vertices, every 3 = one triangle, every 6 = one quad
        short[] indices = new short[]
        {
            5,
            4,
            7,
            5,
            7,
            6, // back face
            0,
            1,
            2,
            0,
            2,
            3, // front face
            4,
            5,
            1,
            4,
            1,
            0, // bottom face
            3,
            2,
            6,
            3,
            6,
            7, // top face
            4,
            0,
            3,
            4,
            3,
            7, // left face
            1,
            5,
            6,
            1,
            6,
            2, // right face
        };
        // Store the triangle count
        _triangleCount = indices.Length / 3;
        // Create the vertex buffer
        _vertexBuffer = new VertexBuffer(
            GraphicsDevice, // where
            typeof(VertexPositionColor), // format
            verts.Length, // number of vertices it stores
            BufferUsage.WriteOnly // write only for CPU (program), as only GPU will read
        );
        // Input data into the buffer
        _vertexBuffer.SetData(verts);

        _indexBuffer = new IndexBuffer(
            GraphicsDevice,
            IndexElementSize.SixteenBits,
            indices.Length,
            BufferUsage.WriteOnly
        );
        _indexBuffer.SetData(indices);

        // Create a basic effect
        _bEffect = new BasicEffect(GraphicsDevice);
        // Use colours stored at each vertex
        _bEffect.VertexColorEnabled = true;
    }

    // Should run 60 times/second by default
    protected override void Update(GameTime gameTime)
    {
        // Exit on 'esc'
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here
        // Add the total elsaped time to stepTimer
        _stepTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        // If it has been StepInterval seconds since timer reset, run Step()
        if (_stepTimer >= StepInterval)
        {
            _life.Step();
            // subtract rather than a reset to 0, so smaller units are preserved
            _stepTimer -= StepInterval;
        }

        base.Update(gameTime);
    }

    // Runs once per frame
    protected override void Draw(GameTime gameTime)
    {
        // Set background to cornflower blue
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // Enable depth testing so closer triangles hide farther ones
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;

        // Build transformation matrices
        /* Rotate the cube around the y axis per frame
        var world = Matrix4x4.RotationY((float)gameTime.TotalGameTime.TotalSeconds); */
        // Move the camera backwards 20 units (to see the whole thing)
        var view = Matrix4x4.Translation(-4.5f, -4.5f, -20f);
        // Create a perspective projection, 60 degree FOV, window size aspect ratio, 0.1 near clipping plane, 100 far clipping plane
        var proj = Matrix4x4.Perspective(
            MathHelper.ToRadians(60f),
            GraphicsDevice.Viewport.AspectRatio,
            0.1f,
            100f
        );

        // Give the shader XNA format translation matrices
        // _bEffect.World = world.ToXna();
        _bEffect.View = view.ToXna();
        _bEffect.Projection = proj.ToXna();

        // Set buffer so GPU uses correct vertexes
        GraphicsDevice.SetVertexBuffer(_vertexBuffer);
        // Set buffer so GPU uses correct indices
        GraphicsDevice.Indices = _indexBuffer;
        // Loop through each cell in the grid
        for (int x = 0; x < _life.Width; x++)
        {
            for (int y = 0; y < _life.Height; y++)
            {
                for (int z = 0; z < _life.Depth; z++)
                {
                    // Only alive cells get rendered
                    if (!_life.Get(x, y, z))
                        continue;
                    // Create a translation matrix to move the unit cube to the correct position in the world based on the grid
                    var world = Matrix4x4.Translation(x, y, z);
                    _bEffect.World = world.ToXna();
                    // Render the cube
                    foreach (var pass in _bEffect.CurrentTechnique.Passes)
                    {
                        pass.Apply();
                        GraphicsDevice.DrawIndexedPrimitives(
                            PrimitiveType.TriangleList,
                            0,
                            0,
                            _triangleCount
                        );
                    }
                }
            }
        }
        base.Draw(gameTime);
    }
}
