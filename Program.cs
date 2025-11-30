//*****************************************************************************
//** 59. Spiral Matrix II                                           leetcode **
//*****************************************************************************
//** Numbers wind in quiet grace, a spiral soft and tight;                   **
//** Each step checks the path ahead, turning when it’s right.               **
//** Square by square the matrix blooms, filling every space;                **
//** Order drawn from careful moves, a perfect nested trace.                 **
//*****************************************************************************

/**
 * Return an array of arrays of size *returnSize.
 * The sizes of the arrays are returned as *returnColumnSizes array.
 * Note: Both returned array and *columnSizes array must be malloced, assume caller calls free().
 */
int** generateMatrix(int n, int* returnSize, int** returnColumnSizes) {
    *returnSize = n;
    *returnColumnSizes = malloc(sizeof(int) * n);

    int** ans = malloc(sizeof(int*) * n);
    for(int i = 0; i < n; i++)
    {
        (*returnColumnSizes)[i] = n;
        ans[i] = calloc(n, sizeof(int));
    }

    const int dirs[5] = {0, 1, 0, -1, 0};

    int i = 0;
    int j = 0;
    int k = 0;

    for(int v = 1; v <= n * n; v++)
    {
        ans[i][j] = v;

        int x = i + dirs[k];
        int y = j + dirs[k + 1];

        if(x < 0 || x >= n || y < 0 || y >= n || ans[x][y] != 0)
        {
            k = (k + 1) % 4;
        }

        i += dirs[k];
        j += dirs[k + 1];
    }

    return ans;
}