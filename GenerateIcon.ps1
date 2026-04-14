$code = @"
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public class IconGenerator {
    public static void GenerateIcon(string path) {
        int size = 64;
        using (Bitmap bmp = new Bitmap(size, size)) {
            using (Graphics g = Graphics.FromImage(bmp)) {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                // Draw a simple hard drive/server icon
                int padding = 8;
                int w = size - padding * 2;
                int h = size - padding * 2;
                int cornerRadius = 6;
                
                using (GraphicsPath gp = new GraphicsPath()) {
                    gp.AddArc(padding, padding, cornerRadius * 2, cornerRadius * 2, 180, 90);
                    gp.AddArc(padding + w - cornerRadius * 2, padding, cornerRadius * 2, cornerRadius * 2, 270, 90);
                    gp.AddArc(padding + w - cornerRadius * 2, padding + h - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
                    gp.AddArc(padding, padding + h - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
                    gp.CloseFigure();
                    
                    using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(padding, padding, w, h), Color.FromArgb(0, 120, 215), Color.FromArgb(0, 80, 160), 45)) {
                        g.FillPath(brush, gp);
                    }
                }
                
                // Draw some disk details (lines/dots)
                using (SolidBrush whiteBrush = new SolidBrush(Color.White)) {
                    g.FillRectangle(whiteBrush, padding + 10, padding + 12, w - 20, 4);
                    g.FillRectangle(whiteBrush, padding + 10, padding + 24, w - 20, 4);
                    g.FillEllipse(whiteBrush, padding + 10, padding + 36, 6, 6);
                }
            }
            
            // Save as ICO
            using (FileStream fs = new FileStream(path, FileMode.Create)) {
                // ICO header
                fs.WriteByte(0); fs.WriteByte(0); // Reserved
                fs.WriteByte(1); fs.WriteByte(0); // Type: 1 (Icon)
                fs.WriteByte(1); fs.WriteByte(0); // Image count: 1
                
                // Image directory
                fs.WriteByte((byte)size); // Width
                fs.WriteByte((byte)size); // Height
                fs.WriteByte(0); // Color count
                fs.WriteByte(0); // Reserved
                fs.WriteByte(1); fs.WriteByte(0); // Color planes
                fs.WriteByte(32); fs.WriteByte(0); // Bits per pixel
                
                MemoryStream pngStream = new MemoryStream();
                bmp.Save(pngStream, ImageFormat.Png);
                byte[] pngBytes = pngStream.ToArray();
                
                // Size of image data
                fs.Write(BitConverter.GetBytes((int)pngBytes.Length), 0, 4);
                // Offset of image data (6 header + 16 directory)
                fs.Write(BitConverter.GetBytes(22), 0, 4);
                
                // Image data
                fs.Write(pngBytes, 0, pngBytes.Length);
            }
        }
    }
}
"@

Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing
[IconGenerator]::GenerateIcon("B:\Dev\RemoteDiskSpaceWidget\icon.ico")
