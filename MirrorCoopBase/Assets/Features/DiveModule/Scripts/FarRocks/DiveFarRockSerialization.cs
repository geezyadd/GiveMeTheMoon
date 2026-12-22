using Mirror;

namespace Features.DiveModule.FarRocks {
    // A far rock over the network: 23 bytes, an empty place 4. Mirror finds these by their signature.
    public static class DiveFarRockSerialization {
        public static void WriteDiveFarRock(this NetworkWriter writer, DiveFarRock rock) {
            writer.WriteFloat(rock.Size);
            if (rock.IsEmpty)
                return;

            writer.WriteVector3(rock.Position);
            writer.WriteUInt(Compression.CompressQuaternion(rock.Rotation));
            writer.WriteByte(rock.SizeClassIndex);
            writer.WriteByte(rock.ShapeIndex);
            writer.WriteByte(rock.VeinVariant);
        }

        public static DiveFarRock ReadDiveFarRock(this NetworkReader reader) {
            float size = reader.ReadFloat();
            if (size <= 0f)
                return default;

            return new DiveFarRock(reader.ReadVector3(), Compression.DecompressQuaternion(reader.ReadUInt()), size,
                reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
        }
    }
}
