package com.example.sistema.de.uma.banco.entity;

import jakarta.persistence.*;
import lombok.Getter;
import lombok.Setter;

@Getter
@Entity
@Table(name = "clientes")
public class Cliente {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @Setter
    private String nome;

    @Setter
    @Column(unique = true, nullable = false)
    private String cpf;

    private String rg;

    @Setter
    @Column(unique = true)
    private String email;

    @Setter
    private String telefone;

    @Setter
    private String endereco;

    @Setter
    private String senha;

    private String agencia;
    private String numeroConta;
    private Double saldo;


    // Construtor vazio (obrigatório pro JPA)
    public Cliente() {
    }

    public void setSenha(String senhaCriptografada) {
        this.senha = senhaCriptografada;
    }



    // Getters e Setters


}