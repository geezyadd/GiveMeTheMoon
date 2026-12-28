using System.Collections.Generic;
using System.IO;
using Features.DiveModule.Continuation;
using Features.DiveModule.FarRocks;
using UnityEngine;

namespace Features.RunSaveModule {
    // Packs a dive's field into bytes, some 40 a rock: thousands of them as text would be megabytes.
    public static class RunSaveFieldCodec {
        public static byte[] Pack(DiveSavedField field) {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(field.Islands.Count);
            foreach (Vector3 island in field.Islands)
                Write(writer, island);

            writer.Write(field.Rocks.Count);
            foreach (DiveSavedRock saved in field.Rocks) {
                DiveFarRock rock = saved.Rock;
                Write(writer, rock.Position);
                writer.Write(rock.Rotation.x);
                writer.Write(rock.Rotation.y);
                writer.Write(rock.Rotation.z);
                writer.Write(rock.Rotation.w);
                writer.Write(rock.Size);
                writer.Write(rock.SizeClassIndex);
                writer.Write(rock.ShapeIndex);
                writer.Write(rock.VeinVariant);
                writer.Write(saved.Health);
            }

            writer.Flush();
            return stream.ToArray();
        }

        // savedClasses: the size classes the packed numbers mean; a rock of a class that is no longer there is left out.
        public static DiveSavedField Unpack(byte[] packed, IReadOnlyList<string> savedClasses, IReadOnlyList<string> classes) {
            var field = new DiveSavedField();
            using var reader = new BinaryReader(new MemoryStream(packed));
            int islandCount = reader.ReadInt32();
            for (int i = 0; i < islandCount; i++)
                field.Islands.Add(ReadVector(reader));

            int rockCount = reader.ReadInt32();
            for (int i = 0; i < rockCount; i++) {
                Vector3 position = ReadVector(reader);
                var rotation = new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                float size = reader.ReadSingle();
                int sizeClass = IndexOf(classes, savedClasses[reader.ReadByte()]);
                int shape = reader.ReadByte();
                int veinVariant = reader.ReadByte();
                float health = reader.ReadSingle();
                if (sizeClass >= 0)
                    field.Rocks.Add(new DiveSavedRock(new DiveFarRock(position, rotation, size, sizeClass, shape, veinVariant), health));
            }

            return field;
        }

        private static int IndexOf(IReadOnlyList<string> classes, string name) {
            for (int i = 0; i < classes.Count; i++)
                if (classes[i] == name)
                    return i;

            return -1;
        }

        private static void Write(BinaryWriter writer, Vector3 vector) {
            writer.Write(vector.x);
            writer.Write(vector.y);
            writer.Write(vector.z);
        }

        private static Vector3 ReadVector(BinaryReader reader) =>
            new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
    }
}
