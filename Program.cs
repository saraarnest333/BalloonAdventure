using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Collections.Generic;
using System;

namespace BalloonAdventure
{
    public static class Program
    {
        public static void Main()
        {
            var settings = new NativeWindowSettings
            {
                ClientSize = new Vector2i(1000, 750),
                Title = "Balloon Adventure",
                APIVersion = new System.Version(3, 3),
                Profile = ContextProfile.Core,
                Flags = ContextFlags.ForwardCompatible
            };

            using var game = new Game(GameWindowSettings.Default, settings);
            game.Run();
        }
    }

    public class Game : GameWindow
    {
        private const float Width = 800f, Height = 600f;

        private Renderer _renderer;
        private readonly Landscape _landscape = new();
        private readonly Fireworks _fireworks = new();
        private readonly List<Balloon> _balloons = new();
        private readonly List<Cloud> _clouds = new();
        private readonly List<Bird> _birds = new();

        private Balloon _main;
        private float _wind = 1f;
        private float _time;
        private bool _night;
        private bool _mirror;

        public Game(GameWindowSettings gws, NativeWindowSettings nws) : base(gws, nws) { }

        protected override void OnLoad()
        {
            base.OnLoad();
            _renderer = new Renderer();
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            CreateScene();
        }

        private void CreateScene()
        {
            _balloons.Clear();
            _clouds.Clear();
            _birds.Clear();

            _main = new Balloon(520, 330, 1.3f, 20f, 0);
            _balloons.Add(new Balloon(100, 350, 0.8f, 35f, 2));
            _balloons.Add(new Balloon(270, 450, 1.0f, 15f, 1));
            _balloons.Add(new Balloon(700, 400, 0.9f, 50f, 3));
            _balloons.Add(_main);

            _clouds.Add(new Cloud(110, 520, 1.0f, 12f));
            _clouds.Add(new Cloud(430, 545, 0.8f, 20f));
            _clouds.Add(new Cloud(720, 470, 0.6f, 8f));

            _birds.Add(new Bird(150, 500, 60f));
            _birds.Add(new Bird(190, 480, 60f));
            _birds.Add(new Bird(600, 530, 85f));

            _wind = 1f;
            _night = false;
            _mirror = false;
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            float dt = (float)args.Time;                    // Delta Time
            _time += dt;
            var kb = KeyboardState;

            if (kb.IsKeyPressed(Keys.Escape)) Close();

            // Main balloon
            if (kb.IsKeyDown(Keys.Up)) _main.Position.Y += 120f * dt;
            if (kb.IsKeyDown(Keys.Down)) _main.Position.Y -= 120f * dt;
            if (kb.IsKeyDown(Keys.Left)) _main.Position.X -= 120f * dt;
            if (kb.IsKeyDown(Keys.Right)) _main.Position.X += 120f * dt;
            if (kb.IsKeyDown(Keys.Z)) _main.Scale += 0.8f * dt;
            if (kb.IsKeyDown(Keys.X)) _main.Scale -= 0.8f * dt;
            _main.Scale = MathHelper.Clamp(_main.Scale, 0.5f, 2.2f);

            // Wind
            if (kb.IsKeyPressed(Keys.A)) _wind = -MathF.Abs(_wind);
            if (kb.IsKeyPressed(Keys.D)) _wind = MathF.Abs(_wind);
            if (kb.IsKeyPressed(Keys.W)) _wind = Math.Clamp(_wind * 1.3f, -4f, 4f);
            if (kb.IsKeyPressed(Keys.S)) _wind = MathF.Abs(_wind) > 0.3f ? _wind / 1.3f : _wind;

            // Effects
            if (kb.IsKeyPressed(Keys.C)) foreach (var b in _balloons) b.NextColor();
            if (kb.IsKeyPressed(Keys.N)) _night = !_night;
            if (kb.IsKeyPressed(Keys.M)) _mirror = !_mirror;
            if (kb.IsKeyPressed(Keys.R)) CreateScene();
            if (kb.IsKeyPressed(Keys.Space)) _fireworks.Explode(_main.Position + new Vector2(0, 120));

            foreach (var b in _balloons) b.Update(dt, _wind);
            foreach (var c in _clouds) c.Update(dt, _wind);
            foreach (var b in _birds) b.Update(dt, _wind);
            _main.Position.Y = MathHelper.Clamp(_main.Position.Y, 130f, 520f);
            _fireworks.Update(dt);
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButton.Left) return;

            // Window pixels (origin top-left) -> world (origin bottom-left)
            float x = MousePosition.X / ClientSize.X * Width;
            float y = (1f - MousePosition.Y / ClientSize.Y) * Height;
            if (_mirror) x = Width - x;
            _fireworks.Explode(new Vector2(x, y));
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            GL.Clear(ClearBufferMask.ColorBufferBit);

            Matrix4 projection = Matrix4.CreateOrthographicOffCenter(0, Width, 0, Height, -1f, 1f);
            if (_mirror)                                    // Reflection around the vertical axis
                projection = Matrix4.CreateScale(-1f, 1f, 1f)
                           * Matrix4.CreateTranslation(Width, 0f, 0f) * projection;

            float light = _night ? 0.45f : 1f;
            _renderer.Begin(projection, light);

            DrawSky();
            _renderer.SetLight(light);
            foreach (var c in _clouds) c.Draw(_renderer);
            _landscape.Draw(_renderer, _time, _wind);
            foreach (var b in _birds) b.Draw(_renderer);
            foreach (var b in _balloons) b.Draw(_renderer);

            _renderer.SetLight(1f);                         // fireworks stay bright
            _fireworks.Draw(_renderer);

            SwapBuffers();
        }

        private void DrawSky()
        {
            _renderer.SetLight(1f);
            Color4 top = _night ? new Color4(0.02f, 0.03f, 0.12f, 1f) : new Color4(0.20f, 0.65f, 0.98f, 1f);
            Color4 bottom = _night ? new Color4(0.12f, 0.15f, 0.35f, 1f) : new Color4(0.75f, 0.92f, 1f, 1f);

            _renderer.Draw(PrimitiveType.TriangleFan,
                new[] { new Vector2(0, 0), new Vector2(Width, 0), new Vector2(Width, Height), new Vector2(0, Height) },
                new[] { bottom, bottom, top, top }, Matrix4.Identity);

            if (_night)
            {
                var stars = new Vector2[80];
                for (int i = 0; i < stars.Length; i++)
                    stars[i] = new Vector2(i * 137 % 800, 220 + i * 89 % 370);
                GL.PointSize(2f);
                _renderer.Draw(PrimitiveType.Points, stars, new[] { Color4.White }, Matrix4.Identity);
                _renderer.Circle(new Vector2(700, 530), 30, Color4.LightYellow, Matrix4.Identity);
            }
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            GL.Viewport(0, 0, e.Width, e.Height);
        }

        protected override void OnUnload()
        {
            _renderer.Dispose();
            base.OnUnload();
        }
    }

    // Shaders + one dynamic VBO. All drawing goes through this class.
    public class Renderer : IDisposable
    {
        private const string VertexSource = @"#version 330 core
layout(location = 0) in vec2 aPos;
layout(location = 1) in vec4 aColor;
uniform mat4 uModel;
uniform mat4 uProjection;
out vec4 vColor;
void main()
{
    gl_Position = uProjection * uModel * vec4(aPos, 0.0, 1.0);
    vColor = aColor;
}";

        private const string FragmentSource = @"#version 330 core
in vec4 vColor;
uniform float uLight;
out vec4 FragColor;
void main()
{
    FragColor = vec4(vColor.rgb * uLight, vColor.a);
}";

        private readonly int _program, _vao, _vbo;
        private readonly int _modelLoc, _projLoc, _lightLoc;

        public Renderer()
        {
            int vs = Compile(ShaderType.VertexShader, VertexSource);
            int fs = Compile(ShaderType.FragmentShader, FragmentSource);
            _program = GL.CreateProgram();
            GL.AttachShader(_program, vs);
            GL.AttachShader(_program, fs);
            GL.LinkProgram(_program);
            GL.GetProgram(_program, GetProgramParameterName.LinkStatus, out int ok);
            if (ok == 0) throw new Exception(GL.GetProgramInfoLog(_program));
            GL.DeleteShader(vs);
            GL.DeleteShader(fs);

            _modelLoc = GL.GetUniformLocation(_program, "uModel");
            _projLoc = GL.GetUniformLocation(_program, "uProjection");
            _lightLoc = GL.GetUniformLocation(_program, "uLight");

            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();
            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            int stride = 6 * sizeof(float);
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
            GL.EnableVertexAttribArray(1);
        }

        private static int Compile(ShaderType type, string source)
        {
            int shader = GL.CreateShader(type);
            GL.ShaderSource(shader, source);
            GL.CompileShader(shader);
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
            if (ok == 0) throw new Exception(GL.GetShaderInfoLog(shader));
            return shader;
        }

        public void Begin(Matrix4 projection, float light)
        {
            GL.UseProgram(_program);
            GL.BindVertexArray(_vao);
            GL.UniformMatrix4(_projLoc, false, ref projection);
            GL.Uniform1(_lightLoc, light);
        }

        public void SetLight(float light) => GL.Uniform1(_lightLoc, light);

        // Generic draw: every vertex has its own color.
        public void Draw(PrimitiveType type, IList<Vector2> points, IList<Color4> colors, Matrix4 model)
        {
            var data = new float[points.Count * 6];
            for (int i = 0; i < points.Count; i++)
            {
                Color4 c = colors[i % colors.Count];
                data[i * 6 + 0] = points[i].X;
                data[i * 6 + 1] = points[i].Y;
                data[i * 6 + 2] = c.R;
                data[i * 6 + 3] = c.G;
                data[i * 6 + 4] = c.B;
                data[i * 6 + 5] = c.A;
            }
            GL.UniformMatrix4(_modelLoc, false, ref model);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, data.Length * sizeof(float), data, BufferUsageHint.StreamDraw);
            GL.DrawArrays(type, 0, points.Count);
        }

        public void Line(Vector2 a, Vector2 b, Color4 color, Matrix4 model)
            => Draw(PrimitiveType.Lines, new[] { a, b }, new[] { color }, model);

        // Filled ellipse (Triangle Fan) with a gradient from center to edge.
        public void Ellipse(Vector2 center, float rx, float ry, Color4 inner, Color4 outer, Matrix4 model, int segments = 40)
        {
            var pts = new List<Vector2> { center };
            var cols = new List<Color4> { inner };
            for (int i = 0; i <= segments; i++)
            {
                float a = MathHelper.TwoPi * i / segments;
                pts.Add(center + new Vector2(rx * MathF.Cos(a), ry * MathF.Sin(a)));
                cols.Add(outer);
            }
            Draw(PrimitiveType.TriangleFan, pts, cols, model);
        }

        public void Circle(Vector2 center, float radius, Color4 color, Matrix4 model)
            => Ellipse(center, radius, radius, color, color, model, 24);

        public void EllipseOutline(Vector2 center, float rx, float ry, Color4 color, Matrix4 model)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i < 40; i++)
            {
                float a = MathHelper.TwoPi * i / 40;
                pts.Add(center + new Vector2(rx * MathF.Cos(a), ry * MathF.Sin(a)));
            }
            Draw(PrimitiveType.LineLoop, pts, new[] { color }, model);
        }

        public void Dispose()
        {
            GL.DeleteBuffer(_vbo);
            GL.DeleteVertexArray(_vao);
            GL.DeleteProgram(_program);
        }
    }

    public class Balloon
    {
        public static readonly Color4[] Palette =
        {
            new Color4(0.85f, 0.15f, 0.25f, 1f), new Color4(0.95f, 0.45f, 0.65f, 1f),
            new Color4(0.65f, 0.45f, 0.85f, 1f), new Color4(0.45f, 0.80f, 0.55f, 1f),
            new Color4(0.98f, 0.65f, 0.10f, 1f), new Color4(0.20f, 0.55f, 0.90f, 1f)
        };

        public Vector2 Position;
        public float Scale;
        public float Speed;
        public int ColorIndex;
        private float _time;

        public Balloon(float x, float y, float scale, float speed, int colorIndex)
        {
            Position = new Vector2(x, y);
            Scale = scale;
            Speed = speed;
            ColorIndex = colorIndex;
            _time = x * 0.05f;
        }

        public void NextColor() => ColorIndex = (ColorIndex + 1) % Palette.Length;

        public void Update(float dt, float wind)
        {
            _time += dt;
            Position.X += Speed * wind * dt;              // Translation
            Position.Y += MathF.Sin(_time * 1.5f) * 8f * dt;
            if (Position.X > 860) Position.X = -60;
            if (Position.X < -60) Position.X = 860;
        }

        public void Draw(Renderer r)
        {
            // Scale -> Rotate -> Translate
            Matrix4 m = Matrix4.CreateScale(Scale, Scale, 1f)
                      * Matrix4.CreateRotationZ(MathF.Sin(_time) * 0.08f)
                      * Matrix4.CreateTranslation(Position.X, Position.Y, 0f);

            Color4 c = Palette[ColorIndex];
            Color4 light = new Color4(c.R * 0.3f + 0.7f, c.G * 0.3f + 0.7f, c.B * 0.3f + 0.7f, 1f);

            r.Ellipse(new Vector2(0, 20), 40, 50, light, c, m);
            r.Ellipse(new Vector2(0, 20), 24, 50, c, light, m);
            r.Ellipse(new Vector2(0, 20), 9, 50, light, c, m);
            r.EllipseOutline(new Vector2(0, 20), 40, 50, c, m);

            r.Line(new Vector2(-18, -23), new Vector2(-9, -48), Color4.SaddleBrown, m);
            r.Line(new Vector2(18, -23), new Vector2(9, -48), Color4.SaddleBrown, m);

            Color4 top = new Color4(0.80f, 0.52f, 0.25f, 1f);
            Color4 bottom = new Color4(0.50f, 0.30f, 0.12f, 1f);
            r.Draw(PrimitiveType.Triangles,
                new[] { new Vector2(-11, -48), new Vector2(11, -48), new Vector2(9, -64),
                        new Vector2(-11, -48), new Vector2(9, -64), new Vector2(-9, -64) },
                new[] { top, top, bottom, top, bottom, bottom }, m);
        }
    }

    public class Cloud
    {
        private Vector2 _position;
        private readonly float _speed, _scale;

        public Cloud(float x, float y, float scale, float speed)
        {
            _position = new Vector2(x, y);
            _scale = scale;
            _speed = speed;
        }

        public void Update(float dt, float wind)
        {
            _position.X += _speed * wind * dt;
            if (_position.X > 880) _position.X = -80;
            if (_position.X < -80) _position.X = 880;
        }

        public void Draw(Renderer r)
        {
            Matrix4 m = Matrix4.CreateScale(_scale, _scale, 1f)
                      * Matrix4.CreateTranslation(_position.X, _position.Y, 0f);
            r.Circle(new Vector2(-28, 0), 18, Color4.White, m);
            r.Circle(new Vector2(0, 10), 28, Color4.White, m);
            r.Circle(new Vector2(30, 0), 20, Color4.White, m);
            r.Ellipse(new Vector2(0, -6), 48, 14, Color4.White, Color4.White, m);
        }
    }

    public class Bird
    {
        private Vector2 _position;
        private readonly float _speed;
        private float _time;

        public Bird(float x, float y, float speed)
        {
            _position = new Vector2(x, y);
            _speed = speed;
            _time = x;
        }

        public void Update(float dt, float wind)
        {
            _time += dt;
            float dir = wind >= 0 ? 1f : -1f;
            _position.X += _speed * dir * dt;
            if (_position.X > 830) _position.X = -30;
            if (_position.X < -30) _position.X = 830;
        }

        public void Draw(Renderer r)
        {
            float wing = MathF.Sin(_time * 8f) * 8f;
            Matrix4 m = Matrix4.CreateTranslation(_position.X, _position.Y, 0f);
            r.Draw(PrimitiveType.LineStrip,
                new[] { new Vector2(-16, wing), new Vector2(-7, 5), new Vector2(0, 0),
                        new Vector2(7, 5), new Vector2(16, wing) },
                new[] { Color4.Black }, m);
        }
    }

    // Static landscape: hills, trees (Shearing = wind sway) and flowers.
    public class Landscape
    {
        public void Draw(Renderer r, float time, float wind)
        {
            Matrix4 id = Matrix4.Identity;
            Color4 lime = new Color4(0.70f, 0.92f, 0.20f, 1f);
            Color4 green = new Color4(0.25f, 0.68f, 0.10f, 1f);

            r.Ellipse(new Vector2(150, 0), 330, 190, lime, green, id, 60);
            r.Ellipse(new Vector2(650, -10), 340, 180, lime, green, id, 60);
            r.Ellipse(new Vector2(400, -40), 360, 160, lime, green, id, 60);

            float[,] trees = { { 70, 130, 1.0f }, { 140, 155, 0.8f }, { 340, 90, 1.2f },
                               { 560, 140, 0.8f }, { 740, 120, 1.0f } };
            for (int i = 0; i < trees.GetLength(0); i++)
                DrawTree(r, trees[i, 0], trees[i, 1], trees[i, 2], MathF.Sin(time * 2f + i) * 0.04f * wind);

            for (int i = 0; i < 14; i++)
                DrawFlower(r, new Vector2(30 + i * 57, 25 + (i * 37 % 60)));
        }

        private void DrawTree(Renderer r, float x, float y, float scale, float shear)
        {
            Matrix4 shearMatrix = Matrix4.Identity;
            shearMatrix.M21 = shear;                       // x' = x + shear * y

            Matrix4 m = Matrix4.CreateScale(scale, scale, 1f) * shearMatrix
                      * Matrix4.CreateTranslation(x, y, 0f);

            r.Draw(PrimitiveType.Triangles,
                new[] { new Vector2(-4, 0), new Vector2(4, 0), new Vector2(4, 30),
                        new Vector2(-4, 0), new Vector2(4, 30), new Vector2(-4, 30) },
                new[] { Color4.SaddleBrown }, m);
            r.Ellipse(new Vector2(0, 60), 22, 42, Color4.LightGreen, Color4.ForestGreen, m);
        }

        private void DrawFlower(Renderer r, Vector2 p)
        {
            Matrix4 id = Matrix4.Identity;
            for (int i = 0; i < 6; i++)
            {
                float a = MathHelper.TwoPi * i / 6;
                r.Circle(p + new Vector2(MathF.Cos(a), MathF.Sin(a)) * 6f, 4f, Color4.White, id);
            }
            r.Circle(p, 3.5f, Color4.Gold, id);
        }
    }

    // Bonus: particle system (explode, fall, fade out).
    public class Fireworks
    {
        private class Particle
        {
            public Vector2 Position, Velocity;
            public Color4 Color;
            public float Life;
        }

        private const float MaxLife = 1.6f;
        private readonly List<Particle> _particles = new();
        private readonly Random _random = new();

        public void Explode(Vector2 center)
        {
            Color4 color = Balloon.Palette[_random.Next(Balloon.Palette.Length)];
            for (int i = 0; i < 150; i++)
            {
                float angle = (float)_random.NextDouble() * MathHelper.TwoPi;
                float speed = 30f + (float)_random.NextDouble() * 150f;
                _particles.Add(new Particle
                {
                    Position = center,
                    Velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed,
                    Color = color,
                    Life = MaxLife
                });
            }
        }

        public void Update(float dt)
        {
            foreach (var p in _particles)
            {
                p.Velocity.Y -= 60f * dt;                  // gravity
                p.Position += p.Velocity * dt;
                p.Life -= dt;
            }
            _particles.RemoveAll(p => p.Life <= 0);
        }

        public void Draw(Renderer r)
        {
            if (_particles.Count == 0) return;

            var points = new Vector2[_particles.Count];
            var colors = new Color4[_particles.Count];
            for (int i = 0; i < _particles.Count; i++)
            {
                var p = _particles[i];
                points[i] = p.Position;
                colors[i] = new Color4(p.Color.R, p.Color.G, p.Color.B, p.Life / MaxLife);
            }
            GL.PointSize(4f);
            r.Draw(PrimitiveType.Points, points, colors, Matrix4.Identity);
        }
    }
}
