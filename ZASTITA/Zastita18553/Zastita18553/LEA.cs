using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zastita18553
{
    public class LEA
    {
        private const int BlockBytes = 16; //128b block
        private const int Rounds = 24;//128b key


        //rounds * 6 32b words
        private readonly uint[] _rk = new uint[Rounds * 6];

        //delta constants
        private static readonly uint[] Delta = new uint[4]
        {
            0xc3efe9db, 0x44626b02, 0x79e27c8a, 0x78df30ec
        };


        public LEA(ReadOnlySpan<byte> key)
        {
            if (key.Length != 16)
                throw new ArgumentException("LEA-128 requires a 16-byte key.");
            ExpandKey(key);
        }


        private static uint ROL(uint x, int r) => (x << r) | (x >> (32 - r));
        private static uint ROR(uint x, int r) => (x >> r) | (x << (32 - r));


        private void ExpandKey(ReadOnlySpan<byte> key)
        {
            uint T0 = BinaryPrimitives.ReadUInt32LittleEndian(key.Slice(0, 4));
            uint T1 = BinaryPrimitives.ReadUInt32LittleEndian(key.Slice(4, 4));
            uint T2 = BinaryPrimitives.ReadUInt32LittleEndian(key.Slice(8, 4));
            uint T3 = BinaryPrimitives.ReadUInt32LittleEndian(key.Slice(12, 4));


            int idx = 0;
            for (int i = 0; i < Rounds; i++)
            {
                uint d = Delta[i & 3];
                T0 = ROL(unchecked(T0 + ROL(d, i)), 1);
                T1 = ROL(unchecked(T1 + ROL(d, i + 1)), 3);
                T2 = ROL(unchecked(T2 + ROL(d, i + 2)), 6);
                T3 = ROL(unchecked(T3 + ROL(d, i + 3)), 11);

                _rk[idx++] = T0; // K[i][0]
                _rk[idx++] = T1; // K[i][1]
                _rk[idx++] = T2; // K[i][2]
                _rk[idx++] = T1; // K[i][3]
                _rk[idx++] = T3; // K[i][4]
                _rk[idx++] = T1; // K[i][5]
            }
        }


        public void EncryptBlock(ReadOnlySpan<byte> input, Span<byte> output)
        {
            if (input.Length < BlockBytes || output.Length < BlockBytes)
                throw new ArgumentException("Block must be 16 bytes.");


            uint X0 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(0, 4));
            uint X1 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(4, 4));
            uint X2 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(8, 4));
            uint X3 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(12, 4));


            int idx = 0;
            for (int i = 0; i < Rounds; i++)
            {
                uint t0 = ROL(unchecked((X0 ^ _rk[idx + 0]) + (X1 ^ _rk[idx + 1])), 9);
                uint t1 = ROR(unchecked((X1 ^ _rk[idx + 2]) + (X2 ^ _rk[idx + 3])), 5); 
                uint t2 = ROR(unchecked((X2 ^ _rk[idx + 4]) + (X3 ^ _rk[idx + 5])), 3);
                uint t3 = X0;
                X0 = t0; X1 = t1; X2 = t2; X3 = t3;
                idx += 6;
            }


            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(0, 4), X0);
            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(4, 4), X1);
            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(8, 4), X2);
            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(12, 4), X3);
        }


        public void DecryptBlock(ReadOnlySpan<byte> input, Span<byte> output)
        {
            if (input.Length < BlockBytes || output.Length < BlockBytes)
                throw new ArgumentException("Block must be 16 bytes.");

            uint Y0 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(0, 4));
            uint Y1 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(4, 4));
            uint Y2 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(8, 4));
            uint Y3 = BinaryPrimitives.ReadUInt32LittleEndian(input.Slice(12, 4));

            int idx = Rounds * 6 - 6;
            for (int r = Rounds - 1; r >= 0; r--)
            {
                uint X0 = Y3; // jer je u enkripciji X3 = stari X0
                uint X1 = (ROR(Y0, 9) - (X0 ^ _rk[idx + 0])) ^ _rk[idx + 1];
                uint X2 = (ROL(Y1, 5) - (X1 ^ _rk[idx + 2])) ^ _rk[idx + 3];
                uint X3 = (ROL(Y2, 3) - (X2 ^ _rk[idx + 4])) ^ _rk[idx + 5];

                Y0 = X0;
                Y1 = X1;
                Y2 = X2;
                Y3 = X3;

                idx -= 6;
            }

            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(0, 4), Y0);
            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(4, 4), Y1);
            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(8, 4), Y2);
            BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(12, 4), Y3);
        }
    }
}
