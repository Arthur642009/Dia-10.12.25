using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dia_10._12._25
{
    public class Questionario
    {
        public int Questões1 { get; set; }
        public int Questões2 { get; set; }
        public int Questões3 { get; set; }
        public int Questões4 { get; set; }
        public int Questões5 { get; set; }
        public int Questões6 { get; set; }
        public int Questões7 { get; set; }
        public int Questões8 { get; set; }
        public int Questões9 { get; set; }
        public int Questões10 { get; set; }
        public int Questões11 { get; set; }
        public int Questões12 { get; set; }
        public int Questões13 { get; set; }
        public int Questões14 { get; set; }
        public int Questões15 { get; set; }
        public int Questões16 { get; set; }
        public int Questões17 { get; set; }
        public int Questões18 { get; set; }
        public int Questões19 { get; set; }
        public int Questões20 { get; set; }
        public int Questões21 { get; set; }
        public int Questões22 { get; set; }
        public int Questões23 { get; set; }
        public int Questões24 { get; set; }
        public int Realista()
        {
            return Questões1 + Questões2 + Questões3 + Questões4;
        }
        public int Investigativo()
        {
            return Questões5 + Questões6 + Questões7 + Questões8;
        }
        public int Artistico()
        {
            return Questões9 + Questões10 + Questões11 + Questões12;
        }
        public int Social()
        {
            return Questões13 + Questões14 + Questões15 + Questões16;
        }
        public int Empreendedor()
        {
            return Questões17 + Questões18 + Questões19 + Questões20;
        }
        public int Convencional()
        {
            return Questões21 + Questões22 + Questões23 + Questões24;
        }
    }
}