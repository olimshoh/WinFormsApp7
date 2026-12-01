using System;
using System.Collections.Generic;
using System.Text;

namespace AbiturientApp
{
    public class TCity
    {
        public string Nazvanie;    // наименование города
        public string Glava;       // фамилия главы
        public int Rajony;         // число районов
        public int Zhiteli;        // число жителей

        // Формат по заданию: «<наименование города> <Фамилия главы> <число районов> <число жителей>»
        public override string ToString()
        {
            return $"{Nazvanie} {Glava} {Rajony} {Zhiteli}";
        }
    }
}
