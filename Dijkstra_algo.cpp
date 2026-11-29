#include<stdio.h>
#include<vector>
using namespace std; 
vector<vector<int>>g;
int n, m;
void nhap();
int main(){
	freopen("input.txt","r",stdin);
	freopen("output.txt","w",stdout);
	nhap();
	return 0;
}
void nhap(){
	scanf("%d",&n);
	scanf("%d",&m);
	g.resize(n+100, vector<int>());//chinh kich thuoc vector, voi moi phan tu con la 1 vector rong
	int u, v;
	for(int i=0; i<m; i++){
		scanf ("%d %d", &u, &v);
		g[u].push_back(v);
		g[v].push_back(u);
	}
}
