// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("H60uDR8iKSYFqWep2CIuLi4qLyyr0gEW4ekckVYuUwDWXT8pO8naeejumIwQawsJ1a86zneoYyd4E25CZ556Kun9gGF0xkQwQJS5ZEo+qQkO8KQNhhFpWeJRD7GegCJjwTtdspeoAyHTornLFT9HPpdzAdKKH09Wn81SUc0OcwnhEH0YwRdKlotDYxElCSo4DU6+dFyQ7gV3V9Ntswm2Qcfk/yfZXGi63pNHKeKexzzx98gwFaCgd7Skk7qFfHa3jfffabtYlCqtLiAvH60uJS2tLi4voH0TCoBT3hfXvF/SaQthX8SgCSCZXO0lmhpgU2scfwp4jLLCnXY0hXIyH99/P4HnPUTCB1/9fN92+r9wf61wn9rTXNZCKUJxnC3w0i0sLi8u");
        private static int[] order = new int[] { 0,2,11,7,6,7,9,12,8,12,11,12,12,13,14 };
        private static int key = 47;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
