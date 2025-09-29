namespace RpgWorld.Common
{
    public static class CharacterExtensions
    {
        // метод розширення
        public static bool IsAlive(this Character character)
        {
            return character.Health > 0;
        }
    }
}
