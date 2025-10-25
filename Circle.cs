namespace OOP_Labb1_ExtraUppgifter
{
    internal class Circle
    {
        public int _radie;

        public Circle(int radie)
        {
            _radie = radie;
        }

        public double GetArea()
        {
            return Math.PI * _radie * _radie;
        }
        public double GetCirucumference()
        {
            return Math.PI * _radie * 2;
        }
        public double GetSphereVolume()
        {
            return _radie * _radie * _radie * Math.PI * 4 / 3;
        }
    }
}
