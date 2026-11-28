using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppHotel2.Models
{
    public class Usuarios
    {
        string? nome, email, senha;

        public string? Nome
        {
            get => nome;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Please, coloca o nome, fi.");

                nome = value;
            }
        }


        public string? Email
        {
            get => email;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Please, coloca o email, fi.");
                email = value;
            }
        }


        public string? Senha
        {
            get => senha;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Please, coloca a senha, fi.");
                senha = value;
            }
        }
    }
}