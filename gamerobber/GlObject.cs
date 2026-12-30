using Silk.NET.OpenGL;

namespace gamerobber
{
    internal class GlObject : IDisposable
    {
        uint vao;

        uint vertices;

        uint colors;

        uint indices;

        uint indexArrayLength;

        GL Gl;

        private bool disposedValue;

        public static unsafe GlObject CreateSquare(GL Gl, float[] faceColor)
        {
            float[] vertexArray = new float[] {
                -100f, 0f, 100f, 0f, 1f, 0f,
                100f, 0f, 100f, 0f, 1f, 0f,
                100f, 0f, -100f, 0f, 1f, 0f,
                -100f, 0f, -100f, 0f, 1f, 0f,
            };

            List<float> colorsList = new List<float>();
            colorsList.AddRange(faceColor);
            colorsList.AddRange(faceColor);
            colorsList.AddRange(faceColor);
            colorsList.AddRange(faceColor);

            float[] colorArray = colorsList.ToArray();

            uint[] indexArray = new uint[] {
                0, 1, 2,
                0, 2, 3,
            };

            return CreateGlObjectFromDescriptions(Gl, vertexArray, colorArray, indexArray);
        }

        internal static unsafe GlObject CreateGlObjectFromDescriptions(GL Gl, float[] vertexArray, float[] colorArray, uint[] indexArray)
        {
            uint vao = Gl.GenVertexArray();
            Gl.BindVertexArray(vao);

            uint offsetPos = 0;
            uint offsetNormal = offsetPos + (3 * sizeof(float));
            uint vertexSize = offsetNormal + (3 * sizeof(float));

            uint vertices = Gl.GenBuffer();
            Gl.BindBuffer(GLEnum.ArrayBuffer, vertices);
            Gl.BufferData(GLEnum.ArrayBuffer, (ReadOnlySpan<float>)vertexArray.AsSpan(), GLEnum.StaticDraw);
            Gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, vertexSize, (void*)offsetPos);
            Gl.EnableVertexAttribArray(0);
            Gl.VertexAttribPointer(2, 3, VertexAttribPointerType.Float, true, vertexSize, (void*)offsetNormal);
            Gl.EnableVertexAttribArray(2);

            Gl.BindBuffer(GLEnum.ArrayBuffer, 0);

            uint colors = Gl.GenBuffer();
            Gl.BindBuffer(GLEnum.ArrayBuffer, colors);
            Gl.BufferData(GLEnum.ArrayBuffer, (ReadOnlySpan<float>)colorArray.AsSpan(), GLEnum.StaticDraw);
            Gl.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, 0, null);
            Gl.EnableVertexAttribArray(1);
            Gl.BindBuffer(GLEnum.ArrayBuffer, 0);

            uint indices = Gl.GenBuffer();
            Gl.BindBuffer(GLEnum.ElementArrayBuffer, indices);
            Gl.BufferData(GLEnum.ElementArrayBuffer, (ReadOnlySpan<uint>)indexArray.AsSpan(), GLEnum.StaticDraw);
            Gl.BindBuffer(GLEnum.ElementArrayBuffer, 0);
            Gl.BindVertexArray(0);

            return new GlObject(Gl, vao, vertices, colors, indices, (uint)indexArray.Length);
        }

        private GlObject(GL Gl, uint vao, uint vertices, uint colors, uint indices, uint indexArrayLength)
        {
            this.Gl = Gl;
            this.vao = vao;
            this.vertices = vertices;
            this.colors = colors;
            this.indices = indices;
            this.indexArrayLength = indexArrayLength;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                Gl.DeleteBuffer(vertices);
                Gl.DeleteBuffer(colors);
                Gl.DeleteBuffer(indices);
                Gl.DeleteVertexArray(vao);

                disposedValue = true;
            }
        }

        ~GlObject()
        {
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        internal unsafe void Draw()
        {
            Gl.BindVertexArray(vao);
            Gl.BindBuffer(GLEnum.ElementArrayBuffer, indices);
            Gl.DrawElements(PrimitiveType.Triangles, indexArrayLength, DrawElementsType.UnsignedInt, null);
            Gl.BindBuffer(GLEnum.ElementArrayBuffer, 0);
            Gl.BindVertexArray(0);
        }
    }
}