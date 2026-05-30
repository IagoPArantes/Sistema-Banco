package com.example.sistema.de.uma.banco.repository;

import com.example.sistema.de.uma.banco.entity.Conta;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.Optional;

public interface ContaRepository extends JpaRepository<Conta, Long> {
    Optional<Conta> findById(Long id);

    Conta findByClienteId(Long id);

    Conta findByNumeroConta(String numeroConta);

    Conta findByNumeroContaAndAgencia(
            String numeroConta,
            String agencia
    );
}
