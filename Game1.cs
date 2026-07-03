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

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        // Define the 8 corners of a unit cube + a colour, centered at origin
        VertexPositionColor[] verts = new VertexPositionColor[]
        {
            new(new Vector3(-0.5f, -0.5f, -0.5f), Color.Red),
            new(new Vector3(0.5f, -0.5f, -0.5f), Color.Green),
            new(new Vector3(0.5f, 0.5f, -0.5f), Color.Blue),
            new(new Vector3(-0.5f, 0.5f, -0.5f), Color.Yellow),
            new(new Vector3(-0.5f, -0.5f, 0.5f), Color.Cyan),
            new(new Vector3(0.5f, -0.5f, 0.5f), Color.Magenta),
            new(new Vector3(0.5f, 0.5f, 0.5f), Color.White),
            new(new Vector3(-0.5f, 0.5f, 0.5f), Color.Black),
        };

        // Create triangles from the vertices, every 3 = one triangle, every 6 = one quad
        short[] indices = new short[]
        {
            0,
            1,
            2,
            0,
            2,
            3, // back face
            4,
            6,
            5,
            4,
            7,
            6, // front face
            0,
            4,
            5,
            0,
            5,
            1, // bottom face
            3,
            2,
            6,
            3,
            6,
            7, // top face
            0,
            3,
            7,
            0,
            7,
            4, // left face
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
        // Rotate the cube around the y axis per frame
        var world = Matrix4x4.RotationY((float)gameTime.TotalGameTime.TotalSeconds);
        // Move the camera backwards 3 units
        var view = Matrix4x4.Translation(0, 0, -3f);
        // Create a perspective projection, 60 degree FOV, window size aspect ratio, 0.1 near clipping plane, 100 far clipping plane
        var proj = Matrix4x4.Perspective(
            MathHelper.ToRadians(60f),
            GraphicsDevice.Viewport.AspectRatio,
            0.1f,
            100f
        );

        // Give the shader XNA format translation matrices
        _bEffect.World = world.ToXna();
        _bEffect.View = view.ToXna();
        _bEffect.Projection = proj.ToXna();

        // Set buffer so GPU uses correct vertexes
        GraphicsDevice.SetVertexBuffer(_vertexBuffer);
        // Set buffer so GPU uses correct indices
        GraphicsDevice.Indices = _indexBuffer;

        //
        foreach (var pass in _bEffect.CurrentTechnique.Passes)
        {
            pass.Apply();
            GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, _triangleCount);
        }

        base.Draw(gameTime);
    }
}
