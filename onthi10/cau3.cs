//Pseudo-code
//Algorithm SelectionSort(arr, n):
//for i from 0 to n - 2:
// minIndex = i
//for j from i + 1 to n - 1:
//if arr[j] < arr[minIndex]:
// minIndex = j
//if minIndex != i:                        
//swap(arr[i], arr[minIndex])

//arr = [64, 25, 12, 22, 11] (n = 5):
//Step 1 (i = 0): Find the minimum in [64, 25, 12, 22, 11], which is 11 (at index 4). Swap 64 and 11 → [11, 25, 12, 22, 64].
//Step 2 (i = 1): Find the minimum in [25, 12, 22, 64], which is 12 (at index 2). Swap 25 and 12 → [11, 12, 25, 22, 64].
//Step 3 (i = 2): Find the minimum in [25, 22, 64], which is 22 (at index 3). Swap 25 and 22 → [11, 12, 22, 25, 64].
//Step 4 (i = 3): Find the minimum in [25, 64], which is 25 (already in its correct position). No swap needed → [11, 12, 22, 25, 64].
//Sorted result: [11, 12, 22, 25, 64].
