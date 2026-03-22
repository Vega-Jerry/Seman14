using System;

namespace BSTApp
{
    public class Nodo
    {
        public int valor;
        public Nodo izquierdo, derecho;

        public Nodo(int valor)
        {
            this.valor = valor;
            izquierdo = null;
            derecho = null;
        }
    }

    public class BST
    {
        private Nodo raiz;

        public BST() { raiz = null; }

        public void Insertar(int valor) { raiz = InsertarRec(raiz, valor); }
        private Nodo InsertarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return new Nodo(valor);
            if (valor < nodo.valor) nodo.izquierdo = InsertarRec(nodo.izquierdo, valor);
            else if (valor > nodo.valor) nodo.derecho = InsertarRec(nodo.derecho, valor);
            return nodo;
        }

        public bool Buscar(int valor) => BuscarRec(raiz, valor);
        private bool BuscarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return false;
            if (nodo.valor == valor) return true;
            return valor < nodo.valor ? BuscarRec(nodo.izquierdo, valor) : BuscarRec(nodo.derecho, valor);
        }

        public void Eliminar(int valor) { raiz = EliminarRec(raiz, valor); }
        private Nodo EliminarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return nodo;
            if (valor < nodo.valor) nodo.izquierdo = EliminarRec(nodo.izquierdo, valor);
            else if (valor > nodo.valor) nodo.derecho = EliminarRec(nodo.derecho, valor);
            else
            {
                if (nodo.izquierdo == null) return nodo.derecho;
                if (nodo.derecho == null) return nodo.izquierdo;
                int min = MinimoValor(nodo.derecho);
                nodo.valor = min;
                nodo.derecho = EliminarRec(nodo.derecho, min);
            }
            return nodo;
        }

        private int MinimoValor(Nodo nodo)
        {
            while (nodo.izquierdo != null) nodo = nodo.izquierdo;
            return nodo.valor;
        }

        public void Inorden()
        {
            InordenRec(raiz);
            Console.WriteLine();
        }
        private void InordenRec(Nodo nodo)
        {
            if (nodo != null)
            {
                InordenRec(nodo.izquierdo);
                Console.Write(nodo.valor + " ");
                InordenRec(nodo.derecho);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BST arbol = new BST();
            int opcion = -1, valor;
            do
            {
                Console.WriteLine("\n--- MENÚ BST ---");
                Console.WriteLine("1. Insertar\n2. Buscar\n3. Eliminar\n4. Mostrar (Inorden)\n0. Salir");
                Console.Write("Opción: ");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese valor: ");
                        if (int.TryParse(Console.ReadLine(), out valor)) arbol.Insertar(valor);
                        else Console.WriteLine("Valor inválido");
                        break;
                    case 2:
                        Console.Write("Valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out valor))
                            Console.WriteLine(arbol.Buscar(valor) ? "Encontrado" : "No encontrado");
                        else Console.WriteLine("Valor inválido");
                        break;
                    case 3:
                        Console.Write("Valor a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out valor)) arbol.Eliminar(valor);
                        else Console.WriteLine("Valor inválido");
                        break;
                    case 4:
                        Console.Write("Árbol (Inorden): ");
                        arbol.Inorden();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
