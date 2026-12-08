namespace DolgozatProject
{
    public class Dolgozat
    {
        internal List<int> Pontok { get; set; } = new List<int>();
        int bukas { get; set; } = 0;
        int elegseges { get; set; } = 0;
        int kozepes { get; set; } = 0;
        int jo { get; set; } = 0;
        int jeles { get; set; } = 0;
        bool ervenytelen { get; set; } = false;

        public void PontFelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new ArgumentException("A számnak 1 és 100 között kell lennie!!!");
            }
            else
            {
                Pontok.Add(x);
            }
        }

        public bool MindenkiMegirta()
        {
            bool doga = true;

            foreach (var item in Pontok)
            {
                if (item == -1)
                {
                    doga = false;
                    return doga;
                }
                else if (item > -1 && item < 101)
                {
                    doga = true;
                    return doga;
                }



            }
            throw new ArgumentException("Nincsenek diákok!");

        }

        public int Bukas()
        {
            bukas = 0;
            foreach (var item in Pontok)
            {
                if (item < 50 && item > -1)
                {
                    bukas++;
                }
                
            }
            return bukas;
        }

        public int Elegseges()
        {
            elegseges = 0;
            foreach (var item in Pontok)
            {
                if (item >= 50 && item <= 60)
                {
                    elegseges++;
                }
            }
            return elegseges;
        }

        public int Kozepes()
        {
            kozepes = 0;
            foreach (var item in Pontok)
            {
                if (item >= 61 && item <= 70)
                {
                    kozepes++;
                }
            }
            return kozepes;
        }

        public int Jo()
        {
            jo = 0;
            foreach(var item in Pontok)
            {
                if(item >= 71 && item <= 80)
                {
                    jo++;
                }
            }
            return jo;
        }

        public int Jeles()
        {
            jeles = 0;
            foreach(var item in Pontok)
            {
                if(item >= 81)
                {
                    jeles++;
                }
            }
            return jeles;
        }

        public bool Gyanus(int kivalok)
        {

            if (kivalok < 0)
            {
                throw new ArgumentException("nem lehet negatív szám!!!");
            }
            else
            {
                int jelesOszt = 0;
                int jeleskivalo = 0;
                foreach (var item in Pontok)
                {
                    if (item >= 81)
                    {
                        jelesOszt++;
                    }
                }
                
                foreach (var item in Pontok)
                {
                    if (item == 100)
                    {
                        jeleskivalo++;
                    }
                }

                if (kivalok != jeleskivalo)
                {
                    throw new ArgumentException("Annyi kiváló dolgoza számot adj meg amennyi létezik!!!");
                }

                if (kivalok < jelesOszt)
                {
                    return true;
                }
                else if (kivalok == jelesOszt)
                {
                    return false;
                }
            }
            throw new ArgumentException("Add meg jól az adatokat!!!");
        }

        public bool Ervenytelen()
        {
            int osszDoga = 0;
            int nemIrt = 0;
            foreach(var item in Pontok)
            {
                osszDoga++;
                if (item == -1)
                {
                    nemIrt++;
                }
            }
            if(osszDoga-nemIrt <= nemIrt)
            {
                ervenytelen = true;
                return ervenytelen;
            }
            else
            {
                ervenytelen = false;
                return ervenytelen;
            }
        }
    }


}
