using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zastita18553
{
    public class LEA_PCBC
    {
        private readonly LEA _lea;


        public LEA_PCBC(byte[] key)
        {
            _lea = new LEA(key);
        }

        public byte[] Encrypt(byte[] plaintext, byte[] iv)
        {
            if (iv == null || iv.Length != 16) throw new ArgumentException("IV must be 16 bytes.");
            if (plaintext == null) plaintext = Array.Empty<byte>();


            // PKCS7 padding
            int padLen = 16 - (plaintext.Length % 16);
            byte[] input = new byte[plaintext.Length + padLen];
            Buffer.BlockCopy(plaintext, 0, input, 0, plaintext.Length);
            for (int i = 0; i < padLen; i++) input[plaintext.Length + i] = (byte)padLen;


            byte[] output = new byte[input.Length];


            var block = new byte[16];
            var outBlock = new byte[16];


            byte[] prevC = new byte[16];
            byte[] prevP = new byte[16];
            Buffer.BlockCopy(iv, 0, prevC, 0, 16);
            Array.Clear(prevP, 0, 16);


            for (int off = 0; off < input.Length; off += 16)
            {
                // X = P[i] XOR (i==0 ? IV : (P[i-1] XOR C[i-1]))
                for (int j = 0; j < 16; j++)
                {
                    byte xorMask = (off == 0) ? iv[j] : (byte)(prevP[j] ^ prevC[j]);
                    block[j] = (byte)(input[off + j] ^ xorMask);
                }


                _lea.EncryptBlock(block, outBlock);

                Buffer.BlockCopy(outBlock, 0, output, off, 16);

                Buffer.BlockCopy(input, off, prevP, 0, 16);
                Buffer.BlockCopy(output, off, prevC, 0, 16);
            }


            return output;
        }


        public byte[] Decrypt(byte[] ciphertext, byte[] iv)
        {
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV must be 16 bytes.");
            if (ciphertext == null || ciphertext.Length % 16 != 0)
                throw new ArgumentException("Ciphertext length must be a multiple of 16.");

            byte[] output = new byte[ciphertext.Length];

            //var block = new byte[16];
            //var plainBlock = new byte[16];

            byte[] prevC = new byte[16];
            byte[] prevP = new byte[16];
            Buffer.BlockCopy(iv, 0, prevC, 0, 16);
            Array.Clear(prevP, 0, 16);

            var block = new byte[16];
            var decrypted = new byte[16];

            for (int off = 0; off < ciphertext.Length; off += 16)
            {
                Buffer.BlockCopy(ciphertext, off, block, 0, 16);

                // D(C[i])
                _lea.DecryptBlock(block, decrypted);

                // P[i] = D(C[i]) XOR (i==0 ? IV : (P[i-1] XOR C[i-1]))
                for (int j = 0; j < 16; j++)
                {
                    byte xorMask = (off == 0) ? iv[j] : (byte)(prevP[j] ^ prevC[j]);
                    output[off + j] = (byte)(decrypted[j] ^ xorMask);
                }

                // update prevP, prevC for next block
                Buffer.BlockCopy(output, off, prevP, 0, 16);   // store P[i]
                Buffer.BlockCopy(block, 0, prevC, 0, 16);     // store C[i]
            }

            // Remove PKCS7 padding
            if (output.Length == 0) return output;
            int padLen = output[output.Length - 1];
            if (padLen <= 0 || padLen > 16) throw new InvalidDataException("Bad padding.");
            for (int i = 1; i <= padLen; i++)
                if (output[output.Length - i] != padLen) throw new InvalidDataException("Bad padding.");


            byte[] unpadded = new byte[output.Length - padLen];
            Buffer.BlockCopy(output, 0, unpadded, 0, unpadded.Length);
            return unpadded;
        }
    }
}
