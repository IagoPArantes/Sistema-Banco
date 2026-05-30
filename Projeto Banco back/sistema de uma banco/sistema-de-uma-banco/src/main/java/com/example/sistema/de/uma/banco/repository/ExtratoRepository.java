package com.example.sistema.de.uma.banco.repository;

import com.example.sistema.de.uma.banco.entity.Extrato;

import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;

public interface ExtratoRepository
        extends JpaRepository<Extrato, Long> {

    List<Extrato> findByContaOrigemOrContaDestino(
            String contaOrigem,
            String contaDestino
    );
}