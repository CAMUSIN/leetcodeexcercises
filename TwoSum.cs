public class Solution {

    // Solución O(n^2)
    public int[] TwoSumN2(int[] nums, int target) {
        var result = new int[2];
		for(int i = 0; i < nums.Length; i++){
			Console.WriteLine("i=" + i);
			for(int x = 1; x < nums.Length; x++){
				Console.WriteLine("x=" + x);
				if((nums[i] + nums[x]) == target){
					Console.WriteLine("sum=" + (nums[i] + nums[x]));
					result = [i,x];
					return result;
				}
			}
		}
		return result;
    }

    // Solución O(n log n)
    public int[] TwoSumNLog(int[] nums, int target) {
        var elementos = new List<(int valor, int indice)>();
        for(int i = 0; i < nums.Length; i++){
            elementos.Add(nums[i],i);
        }

        elementos.Sort((a,b) => a.valor.CompareTo(b.valor));

        int izquierda = 0;
        int derecha = elementos.Count - 1;

        while(izquierda < derecha){
            int suma = elemntos[izquierda].valor + elementos[derecha].valor;

            if(suma == target){
                return new int[]{elemntos[izquierda].indice + elementos[derecha].indice};
            }
            else if(suma < target){
                izquierda++;
            }
            else{
                derecha--;
            }
        }

        return new int[0];
    }

    // Solución O(n)
    public int[] TwoSumN(int[] nums, int target) {
        Dicionary<int, int> mapa = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++){
            int complemento = target - nums[i];

            if(mapa.ContainsKey(complemento)){
                return new int[]{ mapa[complemento], i};
            }

            if(!mapa.ContainsKey(nums[i])){
                mapa.Add(nums[i],i);
            }
        }

        return new int[0];
    }
}