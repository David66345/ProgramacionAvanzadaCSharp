 bool isSubsequence(string s, string t) {
    int X=0;
    bool R = false;
    if(s==t){
        return true;
    }
    for(int i=0;i<t.length();i++){

    if(s[X]==t[i]){
        X++;
    }
        if(X==s.length()){
        return true;
        }
    }
    return R;
}