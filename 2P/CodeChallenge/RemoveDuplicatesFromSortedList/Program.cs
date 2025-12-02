using System;
using static System.Console;

// Definición de la clase ListNode que representa un nodo en una lista enlazada
public class ListNode
{
    public int val;
    public ListNode next;

    // Constructor de la clase ListNode
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    // Función para eliminar duplicados de una lista enlazada ordenada
    public ListNode DeleteDuplicates(ListNode head)
    {
        // Verificar si la lista está vacía o contiene un solo elemento
        if (head == null || head.next == null)
        {
            return head;
        }

        // Inicializar current para recorrer la lista
        ListNode current = head;

        // Recorrer la lista mientras el nodo actual y el siguiente nodo no sean nulos
        while (current != null && current.next != null)
        {
            // Verificar si el valor del nodo actual es igual al valor del siguiente nodo
            if (current.val == current.next.val)
            {
                // Eliminar el siguiente nodo duplicado al modificar las referencias
                current.next = current.next.next;
            }
            else
            {
                // Avanzar al siguiente nodo
                current = current.next;
            }
        }

        return head;
    }

    // Función para imprimir una lista enlazada
    public void PrintList(ListNode head)
    {
        ListNode current = head;
        while (current != null)
        {
            Write(current.val + " ");
            current = current.next;
        }
        WriteLine();
    }

    public ListNode InsertionSort(ListNode head)
    {
        // Verificar si la lista está vacía o contiene un solo elemento
        if (head == null || head.next == null)
        {
            return head; // Si está vacía o tiene un solo elemento, ya está ordenada
        }

        ListNode? sorted = null; // Inicializar la lista ordenada como vacía
        ListNode current = head; // Inicializar el puntero actual para recorrer la lista original

        while (current != null)
        {
            ListNode next = current.next; // Almacenar el siguiente nodo en la lista original

            if (sorted == null || current.val < sorted.val)
            {
                /* Si la lista ordenada está vacía o el valor del nodo actual es menor
                que el primer nodo de la lista ordenada, insertamos el nodo al principio
                */
                current.next = sorted; // El siguiente nodo del nodo actual apunta a la lista ordenada
                sorted = current; // El nodo actual se convierte en el nuevo primer nodo de la lista ordenada
            }
            else
            {
                // Si el valor del nodo actual es mayor o igual al primer nodo de la lista ordenada,
                // buscamos el lugar adecuado para insertar el nodo en la lista ordenada.
                ListNode search = sorted;
                while (search.next != null && current.val > search.next.val)
                {
                    search = search.next; // Avanzamos en la lista ordenada hasta encontrar el lugar adecuado
                }
                current.next = search.next; // El siguiente nodo del nodo actual apunta al siguiente nodo del nodo de búsqueda
                search.next = current; // El nodo actual se inserta después del nodo de búsqueda
            }

            current = next; // Avanzar al siguiente nodo en la lista original
        }

        return sorted; // Devolver la lista ordenada
    }


    public static void Main(string[] args)
    {
        Solution solution = new Solution();

        // Solicitar al usuario que ingrese los valores de la lista enlazada
        WriteLine("Ingrese los valores de la lista enlazada separados por espacios (ejemplo: 1 1 2 3 3):");
        string? input = ReadLine(); // Lee los datos ingresados
        string[] inputValues = input.Split(' '); // Una vez se ingresan, se se subdivide la cadena en base al espacio solicitado

        ListNode? head = null;
        ListNode? current = null;

        // Crear la lista enlazada a partir de la entrada del usuario
        foreach (string value in inputValues)
        {
            if (int.TryParse(value, out int val)) // Se utiliza el Try para que se de un valor valido, en caso de no serlo se rechaza
            {
                if (head == null)
                {
                    head = new ListNode(val); // Se agrega a la lista el valor, en caso de ser nula el head
                    current = head;
                }
                else
                {
                    current.next = new ListNode(val); // De lo contrario se agrega en el siguiente
                    current = current.next;
                }
            }
            else
            {
                WriteLine($"Valor no válido: {value}");
            }
        }

        // Llamar a la función para ordenar
        ListNode sortedList = solution.InsertionSort(head);
        // Llamar a la función para eliminar duplicados y mostrar el resultado
        ListNode result = solution.DeleteDuplicates(sortedList);

        WriteLine("Lista enlazada sin duplicados:");
        solution.PrintList(result);
    }
}
