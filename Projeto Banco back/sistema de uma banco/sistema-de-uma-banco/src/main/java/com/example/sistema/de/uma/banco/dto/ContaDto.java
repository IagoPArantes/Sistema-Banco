package com.example.sistema.de.uma.banco.dto;

public class ContaDto {

    private String numeroConta;
    private String agencia;
    private double saldo;
    private Long clienteId;

    public ContaDto() {
    }

    public ContaDto(String numeroConta, String agencia, double saldo, Long clienteId) {
        this.numeroConta = numeroConta;
        this.agencia = agencia;
        this.saldo = saldo;
        this.clienteId = clienteId;
    }

    public String getNumeroConta() {
        return numeroConta;
    }

    public void setNumeroConta(String numeroConta) {
        this.numeroConta = numeroConta;
    }

    public String getAgencia() {
        return agencia;
    }

    public void setAgencia(String agencia) {
        this.agencia = agencia;
    }

    public double getSaldo() {
        return saldo;
    }

    public void setSaldo(double saldo) {
        this.saldo = saldo;
    }

    public Long getClienteId() {
        return clienteId;
    }

    public void setClienteId(Long clienteId) {
        this.clienteId = clienteId;
    }

    public void save(ContaDto contaDto) {
    }
}