public class BuySell {

    // O(n^2) time complexity
     public int MaxProfitN2(int[] prices) {
        int maxProfit = 0;

        for(int i = 0; i < prices.Length; i++){
            for(int j = i; j < prices.Length; j++){
                int profit = prices[j] - prices[i];
                if(profit > maxProfit) maxProfit = profit;

            }
        }
        return maxProfit;
    }

    public int MaxProfitN(int[] prices) {
        int minPrice = int.MaxValue;
        int maxProfit = 0;

        foreach(int price in prices){
            if(price < minPrice){
                minPrice = price;
            } else {
                int profit = price - minPrice;
                if(profit > maxProfit){
                    maxProfit = profit;
                }
            }
        }
        return maxProfit;
    }

    public int MaxProfitNDiff(int[] prices) {
        int maxProfActual = 0, maxProfGlobal = 0;
        for(int i = 1; i < prices.Length; i++){
            int dif = prices[i] - prices[i - 1];
            maxProfActual = Math.Max(dif, maxProfActual + dif);
            maxProfGlobal = Math.Max(maxProfGlobal,maxProfActual);
        }
        return maxProfGlobal;
    }

}