#include<bits/stdc++.h> //thu vien tong hop
#define N 1e5 + 10  
using namespace std; 
vector<vector<pair<int,int>>>g;
int n, m, u, v;
int vet[N], min_dis[N];
void nhap();
void dijkstra_algo();
FILE *fsteps;

int main(){
	freopen("input.txt","r",stdin);
	freopen("output.txt","w",stdout);
	fsteps = fopen("steps.txt","w");
	nhap();
	dijkstra_algo();
	fclose(fsteps);
	return 0;
}
void nhap(){
	scanf("%d %d %d %d", &n, &m, &u, &v); 
	g.resize(n+100, vector<pair<int,int>>());//chinh kich thuoc vector, voi moi phan tu con la 1 vector rong
	int ut, vt, w;
	for(int i=0; i<m; i++){
		scanf ("%d %d %d", &ut, &vt, &w);
		g[ut].push_back({vt, w});
		g[vt].push_back({ut, w});
	}
}
void dijkstra_algo(){
	for (int i=1; i<=n; i++){
		min_dis[i]=1e9;
		vet[i]=i;  
	}
	min_dis[1]=0;
	priority_queue <pair<int,int>, vector<pair<int,int>>, greater<pair<int,int>>> min_pq;
	min_pq.push({0,u});
	while (!(min_pq.empty())){//lap den khi mang rong (empty:rong)
		pair<int, int> temp = min_pq.top();
		min_pq.pop();
		int u = temp.second;//dinh 
		int d = temp.first;//trong so canh 
		if(d > min_dis[u]){
			fprintf(fsteps, "SKIP %d %d\n", u, d);
			continue;
		}
		fprintf(fsteps, "POP %d %d\n", u, d);
		for(int i=0; i<(int)g[u].size(); i++){
			int v = g[u][i].first;
			int w = g[u][i].second;
			if(min_dis[v] > d + w){
				min_dis[v] = d + w;
				min_pq.push({min_dis[v], v});
				vet[v] = u;
				fprintf(fsteps, "UPDATE %d %d %d\n", u, v, min_dis[v]);
			}
		}
	}
	fprintf(fsteps, "DONE\n");

	if(min_dis[v] == 1e9){
		printf("-1\n");
		return;
	}
	vector<int> truyvet;
	int start = v;
	while (start != u){
		truyvet.push_back(start);
		start = vet[start];
	}
	truyvet.push_back(u);//lay them dinh 1
	reverse(truyvet.begin(), truyvet.end());//dao lai
	printf("%d\n",min_dis[v]);
	for (int i=0; i<(int)truyvet.size(); i++){
		printf("%d  ", truyvet[i]);
	}
}
