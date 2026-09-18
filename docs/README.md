# Teste para o cargo de desenvolvedor - A5 Solution



## Teste Funcional

### 1.  
|  X  |  Y  |  Z  | Resultado |
|:---:|:---:|:---:|:---------:|
|  3  |  2  | 11  | B         |
| 150 |  3  | 455 | C         |
|  7  | -1  | -2  | A         |
| -2  |  5  |  -5 | A         |
| 50  |  3  | 155 | C         |


### 2. 
Inicio 
    leia nota1
    leia nota2
    leia nota3
    media = (nota1 +nota2 + nota3) /3

    se media >= 0 e media <= 4,9
        Resultado = 'Aluno em recuperação'
    senão se meida >= 5 e media <= 6.9
        Resultado = 'Aluno em prova final'
    senão 
        Resultado = 'Aluno aprovado'
    fim-se
Fim 


## Teste Banco de dados 

### 3. 
```SQL
    INSERT INTO Pessoa(Id, Nome, DataNascimento) VALUES(1, 'Fulano de Tal', '01/01/1987');

    UPDATE
        Pessoa
    SET
        Nome = 'Ciclado de Tal',
        DataNascimento = '01/02/1987'
    WHERE
        Id = 1;
``` 

### 4. 
```SQL
    SELECT
        p.Nome,
        en.CEP,
        en.Logradouro,
        en.Bairro,
        en.Cidade,
        en.UF,
        pe.Numero,
        pe.Complemento
    FROM
        Pessoa p
    INNER JOIN
        Pessoa_x_Endereco pe
        ON pe.IdPessoa = p.Id
    INNER JOIN
        Endereco en
        ON en.CEP = pe.CEP
``` 