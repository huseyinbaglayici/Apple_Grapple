using System.Reflection;
using NUnit.Framework;
using Project.Core.Audio;
using UnityEditor;

namespace Project.Tests
{
    public sealed class AudioIdsTests
    {
        private const string LibraryPath = "Assets/Configs/AudioLibrary.asset";

        [Test]
        public void EveryIdIsDefinedInTheLibrary()
        {
            var library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(LibraryPath);
            Assert.That(library, Is.Not.Null, LibraryPath);

            foreach (var field in typeof(AudioIds).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var id = (string)field.GetRawConstantValue();
                Assert.That(library.TryGet(id, out _), Is.True, $"{field.Name} = '{id}'");
            }
        }
    }
}
