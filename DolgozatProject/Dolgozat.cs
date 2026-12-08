namespace DolgozatProject
{
    public class Dolgozat
    {
        List<Dolgozat> pontok = new List<Dolgozat>();

        public Dolgozat()
        {

        }

        public List<Dolgozat> Pontok { get => pontok; set => pontok = value; }

        public void PontFelvesz(int x)
        {
            if (x < 1 || x > 100)
            {
                throw new ArgumentException("A számnak 1 és 100 között kell lennie!!!");
            }
            else
            {
                
            }
        }

        public bool MindenkiMegirta()
        {


        }
    }


}
