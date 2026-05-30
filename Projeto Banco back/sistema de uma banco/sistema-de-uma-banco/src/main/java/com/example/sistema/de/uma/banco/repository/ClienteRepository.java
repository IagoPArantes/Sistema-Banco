package com.example.sistema.de.uma.banco.repository;

import com.example.sistema.de.uma.banco.entity.Cliente;
import org.springframework.data.jpa.repository.JpaRepository;

public interface ClienteRepository extends JpaRepository<Cliente, Long> {

    Cliente findByCpf(String cpf);
}
