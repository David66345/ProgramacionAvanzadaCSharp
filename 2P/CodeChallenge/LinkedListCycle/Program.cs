using static System.Console;

public class ListNode {
    public int val;
    public ListNode next;
    public ListNode(int x) {
        val = x;
        next = null;
    }
}


public class Solution {
    public bool HasCycle(ListNode head) {
        if (head == null || head.next == null) {
            return false; // Si la lista está vacía o solo tiene un nodo, no puede haber un ciclo.
        }

        ListNode advanceOneNode = head; // Inicializamos la "advanceOneNode" en el primer nodo, que avanzara un nodo a la vez.
        ListNode advanceTwoNode = head; // Inicializamos la "advanceTwoNode" en el primer nodo, que avanzara dos nodos a la vez.

        while (advanceTwoNode != null && advanceTwoNode.next != null) {
            advanceOneNode = advanceOneNode.next; // La "advanceOneNode" avanza un nodo.
            advanceTwoNode = advanceTwoNode.next.next; // La "advanceTwoNode" avanza dos nodos.

            if (advanceOneNode == advanceTwoNode) {
                return true; // Si la "advanceOneNode" alcanza a la "advanceTwoNode," hay un ciclo.
            }
        }

        return false; // Si la "advanceTwoNode" alcanza el final de la lista, no hay ciclo.
    }

    static void Main(string[] args) {
        Solution solution = new Solution();
        
        Write("Ingrese la cantidad de nodos en la lista vinculada: ");
        if (int.TryParse(ReadLine(), out int n)) {
            ListNode? head = null;
            ListNode? current = null;

            for (int i = 0; i < n; i++) {
                Write($"Ingrese el valor del nodo {i + 1}: ");
                if (int.TryParse(ReadLine(), out int val)) {
                    ListNode newNode = new ListNode(val);
                    if (current == null) {
                        head = newNode;
                        current = newNode;
                    } else {
                        current.next = newNode;
                        current = newNode;
                    }
                } else {
                    WriteLine("Entrada no válida. Ingrese un número entero.");
                    i--; // Reintentar la entrada para este nodo.
                }
            }

            // Verificar si hay un ciclo en la lista vinculada
            bool hasCycle = solution.HasCycle(head);
            WriteLine($"¿Hay un ciclo en la lista vinculada? {hasCycle}");
        } else {
            WriteLine("Entrada no válida. Ingrese un número entero.");
        }
    }
}
