using System.ComponentModel.Design;

namespace poste
{
    internal class Program
    {
        static void accettazione(List<string> spid, List<string> fin, List<string> sped)
        {
            Console.WriteLine("dimmi il nome  del cliente ");
            string nome = Console.ReadLine();
            Console.WriteLine("dimmi  l eta del cliente  ");
            int eta = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("dimmi la coda a cui vuoi unirti: 1 = spid  2 = Coda Finanziaria 3  =  coda spedizioni");
            int coda = Convert.ToInt32(Console.ReadLine());
            if (eta < 65)
            {
                if (coda == 1)
                {
                    spid.Add(nome);
                    Console.WriteLine("il cliente e stato aggiunto alla coda spid correttamente");
                }
                if (coda == 2)
                {
                    fin.Add(nome);
                    Console.WriteLine("il cliente e stato aggiunto alla coda finanziaria correttamente");
                }
                if (coda == 3)
                {
                    sped.Add(nome);
                    Console.WriteLine("il cliente e stato aggiunto alla coda spedizioni correttamente");
                }
            }
            else
            {
                if (coda == 1)
                {
                    if (spid.Count > 1)
                    {
                        spid.Insert(spid.Count / 2, nome);
                    }
                    else
                    {
                        spid.Add(nome);
                    }
                }
                if (coda == 2)
                {
                    if (fin.Count > 2)
                    {
                        fin.Insert(fin.Count / 2, nome);
                    }
                    else
                    {
                        fin.Add(nome);
                    }
                }
                if (coda == 3)
                {
                    if (sped.Count > 2)
                    {
                        sped.Insert(sped.Count / 2, nome);
                    }
                    else
                    {
                        sped.Add(nome);
                    }
                }
            }

        }
        static void servizio(List<string> spid, List<string> fin, List<string> sped,int contatorespid,int contatorefin,int contatoresped)
        {
           
            Console.WriteLine("dimmi la lista su cui vuoi operare 1=spid 2=fin 3=sped");
            int lista = Convert.ToInt32(Console.ReadLine());
            if (lista == 1)
            {
                if (spid.Count<=0)
                {
                    Console.WriteLine("non e presente nessun cliente da servire ");
                }
                else
                {
                    spid.RemoveAt(0);
                    Console.WriteLine("il cliente e stato rimosso dalla coda  correttamente ");
                    contatorespid++;
                }
            }
            if (lista == 2)
            {
                if (fin.Count <=0)
                {
                    Console.WriteLine("non e presente nessun cliente da servire ");

                }
                else
                {
                    fin.RemoveAt(0);
                    Console.WriteLine("il cliente e stato rimosso dalla coda  correttamente ");
                    contatorefin++;
                }
            }
            if (lista == 3)
            {
                if (sped.Count <=0)
                {
                    Console.WriteLine("non e presente nessun cliente da servire ");
                }
                else
                {
                    sped.RemoveAt(0);
                    Console.WriteLine("il cliente e stato rimosso dalla coda  correttamente ");
                    contatoresped++;
                }
            }
        }
        static void cerca(List<string> spid, List<string> fin, List<string> sped)
        {
            Console.WriteLine("dimmi il nome del cliente che vuoi cercare ");
            string nomec = Console.ReadLine();

           bool spiv= spid.Contains(nomec);
            bool finv= fin.Contains(nomec);
            bool spev = sped.Contains(nomec);
            if (spiv == true)
            {
                Console.WriteLine("il cliente  che hai cercato si trova nella coda spid");
                Console.WriteLine("il cliente e stato rimosso dalla coda spid ");
                int n=spid.IndexOf(nomec);
                string dato = spid[n];
                Console.WriteLine("in quale coda vuoi spostarlo : 1 = finanziaria 2 = spedizioni");
                int codas= Convert.ToInt32(Console.ReadLine());
                if (codas == 1)
                {
                    fin.Add(dato);
                    Console.WriteLine("");
                }
                else
                {
                    sped.Add(dato);
                    Console.WriteLine("");
                }

            }
            if (finv == true)
            {
                Console.WriteLine("il cliente  che hai cercato si trova nella coda finanziaria");
                Console.WriteLine("il cliente e stato rimosso dalla coda finanziaria ");
                int fn = fin.IndexOf(nomec);
                string dato = fin[fn];
                Console.WriteLine("in quale coda vuoi spostarlo : 1 = spid 2 = spedizioni");
                int codaf= Convert.ToInt32(Console.ReadLine());
                if (codaf == 1)
                {
                    spid.Add(dato);
                    Console.WriteLine("il cliente e stato aggiunto alla coda finanziaria ");
                }
                else
                {
                    sped.Add(dato);
                    Console.WriteLine("il cliente e stato aggiunto alla coda spedizioni ");
                }
            }
            if (spev == true)
            {
                Console.WriteLine("il cliente  che hai cercato si trova nella coda spedizione ");
                Console.WriteLine("il cliente e stato rimosso dalla coda spedizione ");
                int pn = sped.IndexOf(nomec);
                string dato = sped[pn];
                Console.WriteLine("in quale coda vuoi spostarlo : 1 = spid 2 = finanziaria ");
                int codae= Convert.ToInt32(Console.ReadLine());
                if (codae == 1)
                {
                    spid.Add(dato);
                    Console.WriteLine("il cliente e stato aggiunto alla coda spid");
                }
                else
                {
                    fin.Add(dato);
                    Console.WriteLine("il cliente e stato aggiunto alla coda finanziaria ");
                }
            }

        }
        static void panoramica (List<string> spid, List<string> fin, List<string> sped, int contatorespid, int contatorefin, int contatoresped)
        {
            Console.WriteLine("Coda SPID:");
            Console.WriteLine();
            Console.WriteLine("numero di persone in attesa : " + spid.Count);
            Console.WriteLine("la coda attuale");
            foreach (string i in spid )
            {
                Console.WriteLine($"{i}");
            }
            Console.WriteLine("il numero di clienti serviti di questsa lista e :" + contatorespid);
            Console.WriteLine();
            Console.WriteLine("Coda FINANZIARIA:");
            Console.WriteLine();
            Console.WriteLine("numero di persone in attesa : " + fin.Count);
            Console.WriteLine("la coda attuale");
            foreach (string l in fin)
            {
                Console.WriteLine($"{l}");
            }
            Console.WriteLine("il numero di clienti serviti di questsa lista e :" + contatorefin);
            Console.WriteLine() ;
            Console.WriteLine("Coda SPED:");
            Console.WriteLine();
            Console.WriteLine("numero di persone in attesa : " + sped.Count);
            Console.WriteLine("la coda attuale");
            foreach (string k in sped)
            {
                Console.WriteLine($"{k}");
            }
            Console.WriteLine("il numero di clienti serviti di questsa lista e :" + contatoresped);
        }
        static void trasferimentoSpid(List<string> spid, List<string> fin)
        {
            string  t = "";
            Console.WriteLine("il portello spid sta chiudendo ");
            Console.WriteLine("TRASFERISCO I CLIENTI IN CODA  SULLA FINANZIARIA ");
            for (int j = 0; j < spid.Count; j++)
            {
                t = spid[j];
                fin.Add(t);
                spid.RemoveAt(j);
            }
            Console.WriteLine("tutti i clienti sono stati trasferiti");
        }
        static void pulizia (List<string> spid, List<string> fin, List<string> sped,string alf)
        {
            bool catp=spid.Contains(alf);
            bool catf=fin.Contains(alf);
            bool cate=sped.Contains(alf);
            if (catp == false)
            {
                foreach (string o in spid)
                {
                    spid.Remove(o);
                    Console.WriteLine("nome sospetto tolto ");
                }
            }
            if (catf == false)
            {
                foreach (string o in fin)
                {
                    fin.Remove(o);
                    Console.WriteLine("nome sospetto tolto ");
                }
            }
            if (cate == false)
            {
                foreach (string o in sped)
                {
                    sped.Remove(o);
                    Console.WriteLine("nome sospetto tolto ");

                }
            }
            Console.WriteLine ("non ci sono nomi sospetti");
        }
        static void Main(string[] args)
        {
            string alf = "abcdefghimnlopqrstuvwxyz";
            int cspid = 0;
            int cfin = 0;
            int csped = 0;
            bool menu = true;
            List<string> codaspedizioni = new List<string>();
            List<string> codafinanziaria = new List<string>();
            List<string> codaspid = new List<string>();
            while (menu == true)
            {
                
                Console.WriteLine();
                Console.WriteLine("0 - chiusura ufficio ");
                Console.WriteLine("1 - accetazione cliente");
                Console.WriteLine("2 - servi cliente ");
                Console.WriteLine("3 - errore biglietto");
                Console.WriteLine("4 - panoramica ufficio ");
                Console.WriteLine("5 - chiusura anticipata portello spid");
                Console.WriteLine("6 - pulizia sistema");
                int scelta = Convert.ToInt32(Console.ReadLine());
                if (scelta == 0)
                {
                    menu = false;
                    Console.WriteLine("lo sportello postale ha chiuso") ;
                }
                if (scelta == 1)
                {
                    accettazione(codaspid, codafinanziaria, codaspedizioni);
                }
                if (scelta == 2)
                {
                    servizio(codaspid, codafinanziaria, codaspedizioni,cspid,cfin,csped);
                }
                if (scelta == 3)
                {
                    cerca(codaspid, codafinanziaria, codaspedizioni);
                }
                if (scelta == 4)
                {
                    panoramica(codaspid, codafinanziaria, codaspedizioni, cspid, cfin, csped);
                }
                if (scelta == 5)
                {
                    trasferimentoSpid(codaspid, codafinanziaria);
                }
                if (scelta == 6)
                {

                    pulizia(codaspid, codafinanziaria, codaspedizioni, alf);
                }

            }
        }
    }
}

