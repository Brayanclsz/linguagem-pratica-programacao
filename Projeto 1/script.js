
function entrar(){
    const email = document.getElementById("email");
    const senha = document.getElementById("senha");
    
    const resultado_validacao = validar_login(email.value, senha.value);

    if(resultado_validacao){
        alert("Usuario altenticado com sucesso!")
    }else{
        alert("Não foi possivel entrar!")
    }
}

function validar_login(email, senha){

    if(email == "" || senha == ""){
        return false;

    }
    return true;

}