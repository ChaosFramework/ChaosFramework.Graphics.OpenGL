using ChaosFramework.Collections.Immutable;
using ChaosFramework.Core;
using ChaosFramework.Math;
using OpenTK.Graphics.OpenGL;

namespace ChaosFramework.Graphics.OpenGl
{
    public class Framebuffer : Disposable
    {
        public readonly ImmutableArray<Texture> textures;
        public readonly Texture depthBuffer;
        public readonly Bounds2i viewport;

        public int frameBufferName { get; private set; }

        public Framebuffer(Bounds2i viewport, Texture[] textures, Texture depthBuffer = null)
        {
            this.viewport = viewport;
            this.textures = textures;
            frameBufferName = GL.GenFramebuffer();
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, frameBufferName);
            Graphics.ThrowErrors();

            if (depthBuffer != null)
            {
                GL.FramebufferTexture(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment, depthBuffer.textureIndex, 0);
                Graphics.ThrowErrors();
            }

            if (textures != null)
            {
                int numAttachments = 0;
                foreach(Texture t in textures)
                    numAttachments += t is TextureArray tt ? tt.numLevels : 1;

                DrawBuffersEnum[] attachments = new DrawBuffersEnum[numAttachments];

                int attachment = 0;
                foreach(Texture tex in textures)
                {
                    Graphics.ThrowErrors();

                    if (tex is TextureArray array)
                        for (int i = 0; i < array.numLevels; ++i)
                        {
                            GL.FramebufferTextureLayer(
                                FramebufferTarget.Framebuffer,
                                FramebufferAttachment.ColorAttachment0 + attachment,
                                tex.textureIndex,
                                0,
                                i
                                );
                            attachments[attachment] = DrawBuffersEnum.ColorAttachment0 + attachment++;
                        }
                    else
                    {
                        GL.FramebufferTexture(
                            FramebufferTarget.Framebuffer,
                            FramebufferAttachment.ColorAttachment0 + attachment,
                            tex.textureIndex,
                            0
                            );
                        attachments[attachment] = DrawBuffersEnum.ColorAttachment0 + attachment++;
                    }
                }

                GL.DrawBuffers(numAttachments, attachments);
                Graphics.ThrowErrors();
            }
        }

        public Framebuffer(int width, int height, Texture[] textures, Texture depthBuffer = null)
            : this(new Bounds2i(0, 0, width, height), textures, depthBuffer)
        { }

        protected override void DoDispose()
        {
            base.DoDispose();
            GL.DeleteFramebuffer(frameBufferName);
            Graphics.ThrowErrors();
        }
    }
}
