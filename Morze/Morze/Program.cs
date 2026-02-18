using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Morze {
    internal class Program {
        static void Main(string[] args) {
            string outpath = "kimenet.txt";

            var abc = AbcBetoltes("src/morzeabc.txt");
            //PrintDict(abc);
            var szoveg_sorok = SzovegBetoltes("src/morze.txt");
            var idezetek = new List<Idezet>();

            szoveg_sorok.ForEach(sor => {
                var osztva = sor.Split(';');

                var szerzo_morze = osztva[0];
                var szoveg_morze = osztva[1];

                idezetek.Add(new Idezet(Morze2Szöveg(szerzo_morze, abc), Morze2Szöveg(szoveg_morze, abc)));

                
                
            });


            Console.WriteLine("Az első idézet szerzője: "+idezetek[0].szerzo);
            Console.WriteLine("A leghosszabb idézet: "+idezetek.OrderBy(i => i.szoveg.Length).Last().ToString());
            Console.WriteLine("Arisztotelész idézetei:");
            idezetek.Where(i => i.szerzo == "ARISZTOTELÉSZ").ToList().ForEach(i => Console.WriteLine(i.szoveg));

            using (var sw = new StreamWriter(File.OpenWrite(outpath))) {
                idezetek.ForEach(i => sw.WriteLine(i.ToString()));
            }

            Console.ReadLine();
        }


        static Dictionary<string, string> AbcBetoltes(string filepath) {
            var content = File.ReadAllLines(filepath, Encoding.Default).Skip(1).ToList();
            var @out = new Dictionary<string, string>();

            content.ForEach(line => {
                var d = line.Trim().Split('\t');
                @out[d[1]] = d[0];
            });

            return @out;
        }


        static string Morze2Szöveg(string morze, Dictionary<string, string> abc) {
            var @out = "";

            var szavak = morze.Replace(new string(' ', 7), ";").Trim().Split(';').ToList();

            szavak.ForEach(szo_m => {
                var szo = szo_m.Replace(new string(' ', 3), ";").Trim().Split(';').ToList();
                var szo_ki = "";
                szo.ForEach(betu => {
                    //Console.WriteLine(betu + "|");
                    szo_ki += abc[betu];
                    //Console.WriteLine(szo_ki);
                });
                @out += szo_ki + " ";
            });


            @out = @out.Trim();
            return @out;
        }


        
        static List<string> SzovegBetoltes(string filepath) {
            return File.ReadAllLines(filepath, Encoding.Default).Skip(1).ToList();
        }

        
        static void PrintDict<T,K>(Dictionary<T,K> dict) {
            dict.Keys.ToList().ForEach(k => Console.WriteLine($"{k.ToString()}: {dict[k].ToString()}"));
        }



        struct Idezet {
            public string szerzo { get; }
            public string szoveg { get; }

            public Idezet(string szerzo,string szoveg) {
                this.szerzo = szerzo;
                this.szoveg = szoveg;
            }

            public override string ToString() {
                return $"{szerzo}: {szoveg}";
            }
        }
    }
}
